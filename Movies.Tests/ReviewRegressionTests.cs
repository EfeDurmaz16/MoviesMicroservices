using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Movies.APP.Domain;
using Movies.APP.Features.Directors;
using Movies.APP.Features.Movies;
using Xunit;

namespace Movies.Tests
{
    public class ReviewRegressionTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly MoviesDb _db;

        public ReviewRegressionTests()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();
            _db = new MoviesDb(new DbContextOptionsBuilder<MoviesDb>()
                .UseSqlite(_connection).Options);
            _db.Database.Migrate();
        }

        public void Dispose()
        {
            _db.Dispose();
            _connection.Dispose();
        }

        private async Task<Movie> AddMovie(string name = "Original", string lastName = "Director")
        {
            var director = new Director { FirstName = "Test", LastName = lastName };
            var genre = new Genre { Name = name + " Genre" };
            var movie = new Movie { Name = name, Director = director, Genre = genre };
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return movie;
        }

        [Theory]
        [InlineData("Drama", "DRAMA", "Nolan", "NOLAN")]
        [InlineData("A.B", "A.B", "C.D", "C.D")]
        [InlineData("Özel", "Özel", "Öztürk", "Öztürk")]
        public async Task Name_filters_match_case_and_treat_punctuation_literally(
            string movieName, string movieFilter, string lastName, string directorFilter)
        {
            var expected = await AddMovie(movieName, lastName);
            await AddMovie("AXB", "CXD");
            var movies = await new MovieQueryHandler(_db).Handle(
                new MovieQueryRequest { Name = " " + movieFilter + " " }, default);
            var directors = await new DirectorQueryHandler(_db).Handle(
                new DirectorQueryRequest { LastName = " " + directorFilter + " " }, default);

            Assert.Equal(expected.Id, Assert.Single(await movies.ToListAsync()).Id);
            Assert.Equal(expected.DirectorId, Assert.Single(await directors.ToListAsync()).Id);
        }

        [Fact]
        public async Task Invalid_director_is_rejected_without_adding_or_changing_a_movie()
        {
            var movie = await AddMovie();
            var directorId = movie.DirectorId;
            var added = await new MovieAddHandler(_db).Handle(
                new MovieAddRequest
                {
                    Name = "Invalid", DirectorId = int.MaxValue, GenreId = movie.GenreId
                }, default);
            var updated = await new MovieUpdateHandler(_db).Handle(
                new MovieUpdateRequest
                {
                    Id = movie.Id, Name = "Changed", DirectorId = int.MaxValue,
                    GenreId = movie.GenreId,
                    TotalRevenue = 100, ReleaseDate = new DateTime(2000, 1, 1)
                }, default);

            Assert.False(added.IsSuccessful);
            Assert.Equal("Director not found!", added.Message);
            Assert.False(updated.IsSuccessful);
            Assert.Equal("Director not found!", updated.Message);
            _db.ChangeTracker.Clear();
            var stored = Assert.Single(await _db.Movies.ToListAsync());
            Assert.Equal("Original", stored.Name);
            Assert.Equal(directorId, stored.DirectorId);
            Assert.Equal(0m, stored.TotalRevenue);
            Assert.Null(stored.ReleaseDate);
        }

        [Fact]
        public async Task Migrated_database_restricts_director_deletion_and_stores_the_genre()
        {
            var movie = await AddMovie();
            var error = await Assert.ThrowsAsync<SqliteException>(() =>
                _db.Database.ExecuteSqlInterpolatedAsync(
                    $"DELETE FROM Directors WHERE Id = {movie.DirectorId}"));
            Assert.Equal(19, error.SqliteErrorCode);
            Assert.True(await _db.Directors.AnyAsync(d => d.Id == movie.DirectorId));
            Assert.True(await _db.Movies.AnyAsync(m => m.Id == movie.Id));
            Assert.NotEmpty(await _db.Database.GetAppliedMigrationsAsync());
            Assert.Empty(await _db.Database.GetPendingMigrationsAsync());

            using var command = _connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM sqlite_master " +
                "WHERE type = 'table' AND name = 'MovieGenres'";
            Assert.Equal(0L, (long)await command.ExecuteScalarAsync());

            command.CommandText = "PRAGMA foreign_key_list(Movies)";
            using var reader = await command.ExecuteReaderAsync();
            var foreignTables = new List<string>();
            while (await reader.ReadAsync())
                foreignTables.Add(reader.GetString(2));
            Assert.Contains("Genres", foreignTables);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Deleting_movie_keeps_genre_and_deleting_linked_genre_is_restricted(bool deleteMovie)
        {
            var movie = await AddMovie();
            var genreId = movie.GenreId;
            _db.ChangeTracker.Clear();

            if (deleteMovie)
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"DELETE FROM Movies WHERE Id = {movie.Id}");

                Assert.Empty(await _db.Movies.ToListAsync());
                Assert.True(await _db.Genres.AnyAsync(g => g.Id == genreId));
                Assert.True(await _db.Directors.AnyAsync(d => d.Id == movie.DirectorId));
            }
            else
            {
                var error = await Assert.ThrowsAsync<SqliteException>(() =>
                    _db.Database.ExecuteSqlInterpolatedAsync(
                        $"DELETE FROM Genres WHERE Id = {genreId}"));

                Assert.Equal(19, error.SqliteErrorCode);
                Assert.True(await _db.Genres.AnyAsync(g => g.Id == genreId));
                Assert.True(await _db.Movies.AnyAsync(m => m.Id == movie.Id));
            }
        }

        [Fact]
        public async Task Director_migration_rejects_orphaned_movies_without_deleting_existing_data()
        {
            const string previous = "20261031130726_AddGenresAndMovieGenres";
            await _db.GetService<IMigrator>().MigrateAsync(previous);
            await _db.Database.ExecuteSqlRawAsync(
                "INSERT INTO Movies (Id, Name, TotalRevenue, DirectorId) VALUES (1, 'Existing film', '0', 7)");

            var error = await Assert.ThrowsAsync<SqliteException>(() => _db.Database.MigrateAsync());

            Assert.Equal(19, error.SqliteErrorCode);
            using (var command = _connection.CreateCommand())
            {
                command.CommandText = "SELECT Name FROM Movies WHERE Id = 1";
                Assert.Equal("Existing film", (string)await command.ExecuteScalarAsync());
            }
            Assert.Equal(previous, (await _db.Database.GetAppliedMigrationsAsync()).Last());
        }
    }
}
