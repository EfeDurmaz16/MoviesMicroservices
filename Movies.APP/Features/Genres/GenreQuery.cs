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
        IRequestHandler<GenreQueryRequest, IQueryable<GenreQueryResponse>>
    {
        public GenreQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Genre> DbQuery()
        {
            return base.DbQuery()
                .Include(g => g.Movies)
                .OrderBy(g => g.Name);
        }

        public Task<IQueryable<GenreQueryResponse>> Handle(
            GenreQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery().Select(g => new GenreQueryResponse
            {
                Id = g.Id,
                Name = g.Name,
                MovieCountR = g.Movies.Count
            });
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim().ToLower();
                query = query.Where(g => g.Name.ToLower().Contains(name));
            }

            return Task.FromResult(query);
        }
    }
}
