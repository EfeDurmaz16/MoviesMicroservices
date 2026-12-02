using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;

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
                var name = request.Name.Trim();
                var folded = name.ToLowerInvariant();
                query = query.Where(genre =>
                    genre.Name.Contains(name) || genre.Name.ToLower().Contains(folded));
            }

            return Task.FromResult(query.Select(genre => new GenreQueryResponse
            {
                Id = genre.Id,
                Name = genre.Name,
                MovieCountR = genre.Movies.Count
            }));
        }
    }
}
