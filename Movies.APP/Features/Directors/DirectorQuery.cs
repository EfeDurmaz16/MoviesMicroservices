using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;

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
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName);
        }

        public Task<IQueryable<DirectorQueryResponse>> Handle(
            DirectorQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery().Select(d => new DirectorQueryResponse
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                IsRetired = d.IsRetired
            });
            if (!string.IsNullOrWhiteSpace(request.LastName))
            {
                var lastName = request.LastName.Trim().ToLower();
                query = query.Where(d => d.LastName.ToLower().Contains(lastName));
            }
            if (request.IsRetired.HasValue)
                query = query.Where(d => d.IsRetired == request.IsRetired);

            return Task.FromResult(query);
        }
    }
}
