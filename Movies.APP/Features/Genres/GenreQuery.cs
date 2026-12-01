using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.APP.Features.Movies;

namespace Movies.APP.Features.Genres
{
    public class GenreQueryRequest : Record,
        IRequest<IQueryable<GenreQueryResponse>>
    {
        public string Name { get; set; }
    }

    public class GenreQueryResponse : Record
    {
        public string Name { get; set; }

        public int MovieCountR { get; set; }
    }

    public class GenreQueryHandler : DbService<Genre>,
        IRequestHandler<GenreQueryRequest,
            IQueryable<GenreQueryResponse>>
    {
        public GenreQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Genre> DbQuery()
        {
            return base.DbQuery()
                .Include(genre => genre.Movies)
                .OrderBy(genre => genre.Name)
                .ThenBy(genre => genre.Id);
        }

        public Task<IQueryable<GenreQueryResponse>> Handle(
            GenreQueryRequest request,
            CancellationToken cancellationToken)
        {
            var query = DbQuery();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim().ToLower();
                query = query.Where(genre => genre.Name.ToLower().Contains(name));
            }

            return Task.FromResult(query.Select(genre => new GenreQueryResponse
            {
                Id = genre.Id,
                Name = genre.Name,
                MovieCountR = genre.Movies.Count
            }));
        }
    }

    public class GenreMoviesQueryRequest : Record,
        IRequest<IQueryable<MovieQueryResponse>>
    {
    }

    public class GenreMoviesQueryHandler : DbService<Movie>,
        IRequestHandler<GenreMoviesQueryRequest, IQueryable<MovieQueryResponse>>
    {
        public GenreMoviesQueryHandler(DbContext db) : base(db)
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
            GenreMoviesQueryRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(
                DbQuery().Where(movie => movie.GenreId == request.Id)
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
