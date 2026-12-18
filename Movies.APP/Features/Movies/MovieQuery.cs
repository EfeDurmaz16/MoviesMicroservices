using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;

namespace Movies.APP.Features.Movies
{
    public class MovieQueryRequest : Record,
        IRequest<IQueryable<MovieQueryResponse>>
    {
        public string Name { get; set; }

        public int? ReleaseYear { get; set; }

        public int? DirectorId { get; set; }

        public int? GenreId { get; set; }
    }

    public class MovieQueryResponse : Record
    {
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public decimal TotalRevenue { get; set; }

        public int DirectorId { get; set; }

        public int GenreId { get; set; }

        public string DirectorNameR { get; set; }

        public string GenreNameR { get; set; }
    }

    public class MovieQueryHandler : DbService<Movie>,
        IRequestHandler<MovieQueryRequest,
            IQueryable<MovieQueryResponse>>
    {
        public MovieQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Movie> DbQuery()
        {
            return base.DbQuery()
                .Include(m => m.Director)
                .Include(m => m.Genre)
                .OrderByDescending(m => m.ReleaseDate)
                .ThenBy(m => m.Name);
        }

        public Task<IQueryable<MovieQueryResponse>> Handle(
            MovieQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery();
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim().ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(name));
            }
            if (request.ReleaseYear.HasValue)
                query = query.Where(m => m.ReleaseDate.HasValue && m.ReleaseDate.Value.Year == request.ReleaseYear);
            if (request.DirectorId.HasValue)
                query = query.Where(m => m.DirectorId == request.DirectorId);
            if (request.GenreId.HasValue)
                query = query.Where(m => m.GenreId == request.GenreId);

            return Task.FromResult(
                query.Select(m => new MovieQueryResponse
            {
                Id = m.Id,
                Name = m.Name,
                ReleaseDate = m.ReleaseDate,
                TotalRevenue = m.TotalRevenue,
                DirectorId = m.DirectorId,
                GenreId = m.GenreId,
                DirectorNameR = m.Director.FirstName + " " + m.Director.LastName,
                GenreNameR = m.Genre.Name
            }));
        }
    }
}
