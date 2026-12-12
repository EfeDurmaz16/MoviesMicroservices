using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Movies.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Movies.APP.Features.Genres
{
    public class GenreAddRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(25)]
        public string Name { get; set; }
    }

    public class GenreAddHandler : DbService<Genre>, IRequestHandler<GenreAddRequest, CommandResponse>
    {
        public GenreAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(GenreAddRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(g => g.Name == request.Name.Trim(), cancellationToken))
                return Error("Genre with the same name already exists!");
            var entity = new Genre
            {
                Name = request.Name.Trim()
            };
            await DbAddAsync(entity, cancellationToken);
            return Success(entity.Id, "Genre added successfully.");
        }
    }
}
