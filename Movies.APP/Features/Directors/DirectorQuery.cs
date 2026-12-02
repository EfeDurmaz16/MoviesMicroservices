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
                var lastName = request.LastName.Trim();
                var folded = lastName.ToLowerInvariant();
                query = query.Where(director =>
                    director.LastName.Contains(lastName) || director.LastName.ToLower().Contains(folded));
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
}
