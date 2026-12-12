using CORE.Domain;
using CORE.Services;
using Movies.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Movies.APP.Features.Genres
{
    public class GenreQueryRequest : IRequest<IQueryable<GenreQueryResponse>>
    {
        public string Name { get; set; }
    }

    public class GenreQueryResponse : Record
    {
        public string Name { get; set; }

        public int MovieCountR { get; set; }
    }

    public class GenreQueryHandler : DbService<Genre>, IRequestHandler<GenreQueryRequest, IQueryable<GenreQueryResponse>>
    {
        public GenreQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Genre> DbQuery()
        {
            return base.DbQuery().Include(g => g.Movies).OrderBy(g => g.Name);
        }

        public Task<IQueryable<GenreQueryResponse>> Handle(GenreQueryRequest request, CancellationToken cancellationToken)
        {
            var entityQuery = DbQuery();
            if (!string.IsNullOrWhiteSpace(request.Name))
                entityQuery = entityQuery.Where(g => g.Name.StartsWith(request.Name.Trim()));

            var query = entityQuery.Select(g => new GenreQueryResponse
            {
                Id = g.Id,
                Name = g.Name,
                MovieCountR = g.Movies.Count
            });
            return Task.FromResult(query);
        }
    }
}
