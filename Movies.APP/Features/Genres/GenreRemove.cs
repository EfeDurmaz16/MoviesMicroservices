using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Movies.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Movies.APP.Features.Genres
{
    public class GenreRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    public class GenreRemoveHandler : DbService<Genre>, IRequestHandler<GenreRemoveRequest, CommandResponse>
    {
        public GenreRemoveHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Genre> DbQuery()
        {
            return base.DbQuery().Include(g => g.Movies);
        }

        public async Task<CommandResponse> Handle(GenreRemoveRequest request, CancellationToken cancellationToken)
        {
            var entity = await DbSingleAsync(request.Id);
            if (entity is null)
                return Error("Genre not found!");
            if (entity.Movies.Any())
                return Error("Genre cannot be removed because it has associated movies!");
            await DbRemoveAsync(entity, cancellationToken);
            return Success(entity.Id, "Genre removed successfully.");
        }
    }
}
