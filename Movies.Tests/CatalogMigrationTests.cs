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
    }
}
