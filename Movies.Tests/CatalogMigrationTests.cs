using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Movies.APP.Domain;
using Xunit;

namespace Movies.Tests
{
    public class CatalogMigrationTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Fresh_and_upgraded_databases_keep_catalog_data_and_only_catalog_tables(bool upgrade)
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var db = new MoviesDb(new DbContextOptionsBuilder<MoviesDb>()
                .UseSqlite(connection).Options);

            if (upgrade)
            {
                await db.GetService<IMigrator>().MigrateAsync("20261102064045_AddDirectors");
                using var legacyTables = connection.CreateCommand();
                legacyTables.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' " +
                    "AND name IN ('Users', 'UserRoles', 'Roles', 'Statuses')";
                Assert.Equal(4L, (long)await legacyTables.ExecuteScalarAsync());

                await db.Database.ExecuteSqlRawAsync(
                    "INSERT INTO Directors (Id, FirstName, LastName, IsRetired) " +
                    "VALUES (1, 'Christopher', 'Nolan', 0)");
                await db.Database.ExecuteSqlRawAsync(
                    "INSERT INTO Genres (Id, Name) VALUES (1, 'Science Fiction')");
                await db.Database.ExecuteSqlRawAsync(
                    "INSERT INTO Movies (Id, Name, ReleaseDate, TotalRevenue, DirectorId) " +
                    "VALUES (1, 'Inception', '2010-07-16 00:00:00', '825.5', 1)");
                await db.Database.ExecuteSqlRawAsync(
                    "INSERT INTO MovieGenres (MovieId, GenreId) VALUES (1, 1)");
                await db.Database.MigrateAsync();
            }
            else
            {
                await db.Database.MigrateAsync();

                var director = new Director { FirstName = "Christopher", LastName = "Nolan" };
                var genre = new Genre { Name = "Science Fiction" };
                db.Movies.Add(new Movie
                {
                    Name = "Inception", Director = director, Genre = genre,
                    ReleaseDate = new DateTime(2010, 7, 16), TotalRevenue = 825.5m
                });
                await db.SaveChangesAsync();
            }

            db.ChangeTracker.Clear();

            var storedDirector = Assert.Single(await db.Directors.ToListAsync());
            Assert.Equal("Nolan", storedDirector.LastName);
            var storedGenre = Assert.Single(await db.Genres.ToListAsync());
            Assert.Equal("Science Fiction", storedGenre.Name);
            var storedMovie = Assert.Single(await db.Movies.ToListAsync());
            Assert.Equal("Inception", storedMovie.Name);
            Assert.Equal(storedDirector.Id, storedMovie.DirectorId);
            Assert.Equal(storedGenre.Id, storedMovie.GenreId);
            Assert.Equal(new DateTime(2010, 7, 16), storedMovie.ReleaseDate);
            Assert.Equal(825.5m, storedMovie.TotalRevenue);
            Assert.Empty(await db.Database.GetPendingMigrationsAsync());

            using var tablesCommand = connection.CreateCommand();
            tablesCommand.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' ORDER BY name";
            var tables = new List<string>();
            await using (var reader = await tablesCommand.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                    tables.Add(reader.GetString(0));
            }
            Assert.Equal(new[]
            {
                "Directors", "Genres", "Movies", "__EFMigrationsHistory", "sqlite_sequence"
            }, tables);

            using var foreignKeysCommand = connection.CreateCommand();
            foreignKeysCommand.CommandText = "PRAGMA foreign_key_check";
            await using var violations = await foreignKeysCommand.ExecuteReaderAsync();
            Assert.False(await violations.ReadAsync());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Removing_movie_genres_selects_the_lowest_link_or_uncategorized(bool hasUncategorized)
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var db = new MoviesDb(new DbContextOptionsBuilder<MoviesDb>()
                .UseSqlite(connection).Options);

            var migrator = db.GetService<IMigrator>();
            const string previousMigration = "20261103185300_RemoveLegacyUsers";
            await migrator.MigrateAsync(previousMigration);
            await db.Database.ExecuteSqlRawAsync("""
                INSERT INTO Directors (Id, FirstName, LastName, IsRetired) VALUES (1, 'Test', 'Director', 0);
                INSERT INTO Genres (Id, Name) VALUES (1, 'Unrelated'), (2, 'Drama'), (3, 'Comedy');
                INSERT INTO Movies (Id, Name, TotalRevenue, DirectorId)
                VALUES (1, 'Linked', '0', 1), (2, 'Unlinked', '0', 1);
                INSERT INTO MovieGenres (MovieId, GenreId) VALUES (1, 3), (1, 2);
                """);
            if (hasUncategorized)
                await db.Database.ExecuteSqlRawAsync("INSERT INTO Genres (Id, Name) VALUES (8, 'Uncategorized')");

            await migrator.MigrateAsync();

            var fallback = await db.Genres.SingleAsync(g => g.Name == "Uncategorized");
            if (hasUncategorized)
                Assert.Equal(8, fallback.Id);
            var movies = await db.Movies.OrderBy(m => m.Id).ToListAsync();
            Assert.Equal(new[] { 2, fallback.Id }, movies.Select(m => m.GenreId));
            Assert.Equal(4, await db.Genres.CountAsync());

            using var column = connection.CreateCommand();
            column.CommandText = """SELECT "notnull" FROM pragma_table_info('Movies') WHERE name = 'GenreId'""";
            Assert.Equal(1L, await column.ExecuteScalarAsync());

            await migrator.MigrateAsync(previousMigration);
            using var links = connection.CreateCommand();
            links.CommandText = "SELECT MovieId, GenreId FROM MovieGenres ORDER BY MovieId";
            await using var reader = await links.ExecuteReaderAsync();
            var pairs = new List<(int, int)>();
            while (await reader.ReadAsync())
                pairs.Add((reader.GetInt32(0), reader.GetInt32(1)));
            Assert.Equal(new[] { (1, 2), (2, fallback.Id) }, pairs);
        }
    }
}
