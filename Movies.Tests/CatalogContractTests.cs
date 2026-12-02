using System.ComponentModel.DataAnnotations;
using CORE.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Movies.API.Controllers;
using Movies.APP.Domain;
using Movies.APP.Features.Directors;
using Movies.APP.Features.Genres;
using Movies.APP.Features.Movies;
using Xunit;

namespace Movies.Tests
{
    public class CatalogContractTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly MoviesDb _db;
        private readonly ServiceProvider _services;
        private readonly IMediator _mediator;

        public CatalogContractTests()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();
            _db = new MoviesDb(new DbContextOptionsBuilder<MoviesDb>().UseSqlite(_connection).Options);
            _db.Database.EnsureCreated();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<DbContext>(_db);
            services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(MovieAddHandler).Assembly));
            _services = services.BuildServiceProvider();
            _mediator = _services.GetRequiredService<IMediator>();
        }

        public void Dispose()
        {
            _services.Dispose();
            _db.Dispose();
            _connection.Dispose();
        }

        [Fact]
        public async Task Movies_controller_returns_no_content_for_empty_reads_and_bad_request_for_invalid_writes()
        {
            var controller = new MoviesController(NullLogger<MoviesController>.Instance, _mediator);
            Assert.IsType<NoContentResult>(await controller.Get(new MovieQueryRequest(), default));
            Assert.IsType<NoContentResult>(await controller.GetById(int.MaxValue, default));

            var badRequest = Assert.IsType<BadRequestObjectResult>(await controller.Post(
                new MovieAddRequest { Name = "Invalid", DirectorId = int.MaxValue, GenreId = 1 }, default));
            var response = Assert.IsType<CommandResponse>(badRequest.Value);
            Assert.False(response.IsSuccessful);
            Assert.Equal("Director not found!", response.Message);
        }

        [Fact]
        public async Task Catalog_queries_return_requested_order()
        {
            var director = new Director { FirstName = "Zoe", LastName = "Anderson" };
            var firstDirector = new Director { FirstName = "Ana", LastName = "Anderson" };
            var lastDirector = new Director { FirstName = "Bob", LastName = "Zimmer" };
            _db.Directors.AddRange(lastDirector, director, firstDirector);
            var firstGenre = new Genre { Name = "Action" };
            var secondGenre = new Genre { Name = "Drama" };
            var lastMovie = new Movie { Name = "Z Film", Director = director, Genre = secondGenre };
            var firstMovie = new Movie { Name = "A Film", Director = director, Genre = firstGenre };
            var middleMovie = new Movie { Name = "M Film", Director = lastDirector, Genre = firstGenre };
            _db.Movies.AddRange(lastMovie, middleMovie, firstMovie);
            await _db.SaveChangesAsync();

            var directors = await _mediator.Send(new DirectorQueryRequest());
            Assert.Equal(new[] { firstDirector.Id, director.Id, lastDirector.Id },
                await directors.Select(item => item.Id).ToListAsync());

            var movies = await _mediator.Send(new MovieQueryRequest());
            Assert.Equal(new[] { firstMovie.Id, middleMovie.Id, lastMovie.Id },
                await movies.Select(item => item.Id).ToListAsync());

            var directorsController = new DirectorsController(NullLogger<DirectorsController>.Instance, _mediator);
            var directorMovies = Assert.IsType<OkObjectResult>(await directorsController.GetMovies(director.Id, default));
            Assert.Equal(new[] { firstMovie.Id, lastMovie.Id },
                Assert.IsType<List<MovieQueryResponse>>(directorMovies.Value).Select(movie => movie.Id));

            var genresController = new GenresController(NullLogger<GenresController>.Instance, _mediator);
            var genreMovies = Assert.IsType<OkObjectResult>(await genresController.GetMovies(firstGenre.Id, default));
            Assert.Equal(new[] { firstMovie.Id, middleMovie.Id },
                Assert.IsType<List<MovieQueryResponse>>(genreMovies.Value).Select(movie => movie.Id));

            var genres = await _mediator.Send(new GenreQueryRequest());
            Assert.Equal(2, (await genres.SingleAsync(genre => genre.Id == firstGenre.Id)).MovieCountR);
        }

        [Fact]
        public void Movie_and_genre_write_requests_reject_names_beyond_their_limits()
        {
            const string name = "Name";
            var overlongName = new string('A', 4096);
            object[] requests =
            {
                new MovieAddRequest { Name = overlongName, DirectorId = 1, GenreId = 1 },
                new MovieUpdateRequest { Name = overlongName, DirectorId = 1, GenreId = 1 },
                new GenreAddRequest { Name = overlongName },
                new GenreUpdateRequest { Name = overlongName }
            };

            foreach (var request in requests)
            {
                var context = new ValidationContext(request) { MemberName = name };
                var errors = new List<ValidationResult>();
                Assert.False(Validator.TryValidateProperty(overlongName, context, errors));
                Assert.Contains(name, Assert.Single(errors).MemberNames);
            }
        }
    }
}
