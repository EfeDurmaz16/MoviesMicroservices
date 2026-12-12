using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Movies.APP.Domain;

namespace Movies.APP.Features.Genres
{
    public class GenreAddRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(25)]
        public string Name { get; set; }
    }

    public class GenreAddHandler : DbService<Genre>,
        IRequestHandler<GenreAddRequest, CommandResponse>
    {
        public GenreAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(GenreAddRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(genreEntity =>
                    genreEntity.Name == request.Name.Trim(),
                        cancellationToken))
                return Error(request.Name + " genre exists!");

            var genreEntity = new Genre
            {
                Name = request.Name.Trim()
            };
            await DbAddAsync(genreEntity, cancellationToken);

            return Success(genreEntity.Id, genreEntity.Name +
                " genre created successfully.");
        }
    }
}
