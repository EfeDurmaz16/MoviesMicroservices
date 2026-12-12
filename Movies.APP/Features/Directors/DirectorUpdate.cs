using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Movies.APP.Domain;

namespace Movies.APP.Features.Directors
{
    public class DirectorUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; }

        public bool IsRetired { get; set; }
    }

    public class DirectorUpdateHandler : DbService<Director>,
        IRequestHandler<DirectorUpdateRequest, CommandResponse>
    {
        public DirectorUpdateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(DirectorUpdateRequest request,
            CancellationToken cancellationToken)
        {
            var directorEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (directorEntity is null)
                return Error("Director not found!");

            directorEntity.FirstName = request.FirstName.Trim();
            directorEntity.LastName = request.LastName.Trim();
            directorEntity.IsRetired = request.IsRetired;
            await DbUpdateAsync(directorEntity, cancellationToken);

            return Success(directorEntity.Id, "Director updated successfully.");
        }
    }
}
