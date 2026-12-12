using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Movies.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Movies.APP.Features.Directors
{
    public class DirectorRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    public class DirectorRemoveHandler : DbService<Director>, IRequestHandler<DirectorRemoveRequest, CommandResponse>
    {
        public DirectorRemoveHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Director> DbQuery()
        {
            return base.DbQuery().Include(d => d.Movies);
        }

        public async Task<CommandResponse> Handle(DirectorRemoveRequest request, CancellationToken cancellationToken)
        {
            var entity = await DbSingleAsync(request.Id);
            if (entity is null)
                return Error("Director not found!");
            if (entity.Movies.Any())
                return Error("Director cannot be removed because it has associated movies!");
            await DbRemoveAsync(entity, cancellationToken);
            return Success(entity.Id, "Director removed successfully.");
        }
    }
}
