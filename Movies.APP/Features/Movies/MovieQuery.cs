using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Movies.APP.Domain;

namespace Movies.APP.Features.Movies
{
    public class MovieQueryRequest : Record,
        IRequest<IQueryable<MovieQueryResponse>>
    {
        public string Name { get; set; }

        [Range(1, 9999, ErrorMessage = "{0} must be between {1} and {2}!")]
        public int? ReleaseYear { get; set; }
    }

    public class MovieQueryResponse : Record
    {
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public decimal TotalRevenue { get; set; }

        public int DirectorId { get; set; }

        public int GenreId { get; set; }

        public string GenreNameR { get; set; }
    }

    public class MovieQueryHandler : DbService<Movie>,
        IRequestHandler<MovieQueryRequest, IQueryable<MovieQueryResponse>>
    {
        public MovieQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Movie> DbQuery()
        {
            return base.DbQuery()
                .Include(movie => movie.Genre)
                .OrderBy(movie => movie.Name)
                .ThenBy(movie => movie.Id);
        }

        public Task<IQueryable<MovieQueryResponse>> Handle(
            MovieQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                var folded = name.ToLowerInvariant();
                query = query.Where(movie =>
                    movie.Name.Contains(name) || movie.Name.ToLower().Contains(folded));
            }

            if (request.ReleaseYear is int releaseYear)
            {
                query = query.Where(movie => movie.ReleaseDate.HasValue &&
                    movie.ReleaseDate.Value.Year == releaseYear);
            }

            return Task.FromResult(query.Select(movie => new MovieQueryResponse
            {
                Id = movie.Id,
                Name = movie.Name,
                ReleaseDate = movie.ReleaseDate,
                TotalRevenue = movie.TotalRevenue,
                DirectorId = movie.DirectorId,
                GenreId = movie.GenreId,
                GenreNameR = movie.Genre.Name
            }));
        }
    }
}
