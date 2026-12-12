using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Movies.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Movies.APP.Features.Movies
{
    public class MovieUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalRevenue { get; set; }
        public int DirectorId { get; set; }
        public int GenreId { get; set; }
    }

    public class MovieUpdateHandler : DbService<Movie>, IRequestHandler<MovieUpdateRequest, CommandResponse>
    {
        private readonly DbContext _db;

        public MovieUpdateHandler(DbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<CommandResponse> Handle(MovieUpdateRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(m => m.Id != request.Id && m.Name == request.Name.Trim(), cancellationToken))
                return Error("Movie with the same name already exists!");
            var entity = await DbSingleAsync(request.Id);
            if (entity is null)
                return Error("Movie not found!");
            if (!await _db.Set<Director>().AnyAsync(d => d.Id == request.DirectorId, cancellationToken))
                return Error("Director not found!");
            if (!await _db.Set<Genre>().AnyAsync(g => g.Id == request.GenreId, cancellationToken))
                return Error("Genre not found!");
            entity.Name = request.Name.Trim();
            entity.ReleaseDate = request.ReleaseDate;
            entity.TotalRevenue = request.TotalRevenue;
            entity.DirectorId = request.DirectorId;
            entity.GenreId = request.GenreId;
            await DbUpdateAsync(entity, cancellationToken);
            return Success(entity.Id, "Movie updated successfully.");
        }
    }
}
