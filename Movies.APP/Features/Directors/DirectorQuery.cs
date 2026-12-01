using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.APP.Features.Movies;

namespace Movies.APP.Features.Directors
{
    public class DirectorQueryRequest : Record,
        IRequest<IQueryable<DirectorQueryResponse>>
    {
        public string LastName { get; set; }

        public bool? IsRetired { get; set; }
    }

    public class DirectorQueryResponse : Record
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public bool IsRetired { get; set; }
    }

    public class DirectorQueryHandler : DbService<Director>,
        IRequestHandler<DirectorQueryRequest, IQueryable<DirectorQueryResponse>>
    {
        public DirectorQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Director> DbQuery()
        {
            return base.DbQuery()
                .OrderBy(director => director.LastName)
                .ThenBy(director => director.FirstName)
                .ThenBy(director => director.Id);
        }

        public Task<IQueryable<DirectorQueryResponse>> Handle(
            DirectorQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery();

            if (!string.IsNullOrWhiteSpace(request.LastName))
            {
                var lastName = request.LastName.Trim().ToLower();
                query = query.Where(director =>
                    director.LastName.ToLower().Contains(lastName));
            }

            if (request.IsRetired.HasValue)
                query = query.Where(director => director.IsRetired == request.IsRetired.Value);

            return Task.FromResult(query.Select(director => new DirectorQueryResponse
            {
                Id = director.Id,
                FirstName = director.FirstName,
                LastName = director.LastName,
                IsRetired = director.IsRetired
            }));
        }
    }

    public class DirectorMoviesQueryRequest : Record,
        IRequest<IQueryable<MovieQueryResponse>>
    {
    }

    public class DirectorMoviesQueryHandler : DbService<Movie>,
        IRequestHandler<DirectorMoviesQueryRequest, IQueryable<MovieQueryResponse>>
    {
        public DirectorMoviesQueryHandler(DbContext db) : base(db)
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
            DirectorMoviesQueryRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(
                DbQuery().Where(movie => movie.DirectorId == request.Id)
                    .Select(movie => new MovieQueryResponse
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
