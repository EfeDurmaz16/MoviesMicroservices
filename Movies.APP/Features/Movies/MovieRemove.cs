using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Movies.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Movies.APP.Features.Movies
{
    public class MovieRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    public class MovieRemoveHandler : DbService<Movie>, IRequestHandler<MovieRemoveRequest, CommandResponse>
    {
        public MovieRemoveHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(MovieRemoveRequest request, CancellationToken cancellationToken)
        {
            var entity = await DbSingleAsync(request.Id);
            if (entity is null)
                return Error("Movie not found!");
            await DbRemoveAsync(entity, cancellationToken);
            return Success(entity.Id, "Movie removed successfully.");
        }
    }
}
