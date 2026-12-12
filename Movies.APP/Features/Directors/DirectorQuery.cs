using CORE.Domain;
using CORE.Services;
using Movies.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Movies.APP.Features.Directors
{
    public class DirectorQueryRequest : IRequest<IQueryable<DirectorQueryResponse>>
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

    public class DirectorQueryHandler : DbService<Director>, IRequestHandler<DirectorQueryRequest, IQueryable<DirectorQueryResponse>>
    {
        public DirectorQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Director> DbQuery()
        {
            return base.DbQuery().OrderBy(d => d.LastName).ThenBy(d => d.FirstName);
        }

        public Task<IQueryable<DirectorQueryResponse>> Handle(DirectorQueryRequest request, CancellationToken cancellationToken)
        {
            var entityQuery = DbQuery();
            if (!string.IsNullOrWhiteSpace(request.LastName))
                entityQuery = entityQuery.Where(d => d.LastName.StartsWith(request.LastName.Trim()));
            if (request.IsRetired.HasValue)
                entityQuery = entityQuery.Where(d => d.IsRetired == request.IsRetired);

            var query = entityQuery.Select(d => new DirectorQueryResponse
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                IsRetired = d.IsRetired
            });
            return Task.FromResult(query);
        }
    }
}
