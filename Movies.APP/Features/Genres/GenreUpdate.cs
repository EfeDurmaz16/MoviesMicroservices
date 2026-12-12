using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Movies.APP.Domain;

namespace Movies.APP.Features.Genres
{
    public class GenreUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(25)]
        public string Name { get; set; }
    }

    public class GenreUpdateHandler : DbService<Genre>,
        IRequestHandler<GenreUpdateRequest, CommandResponse>
    {
        public GenreUpdateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(GenreUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(genreEntity => genreEntity.Id != request.Id &&
                    genreEntity.Name == request.Name.Trim(),
                        cancellationToken))
                return Error($"{request.Name} genre exists!");

            var genreEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (genreEntity is null)
                return Error("Genre not found!");

            genreEntity.Name = request.Name.Trim();
            await DbUpdateAsync(genreEntity, cancellationToken);

            return Success(genreEntity.Id,
                $"{genreEntity.Name} genre updated successfully.");
        }
    }
}
