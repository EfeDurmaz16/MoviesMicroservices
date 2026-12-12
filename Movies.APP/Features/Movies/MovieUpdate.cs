using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Movies.APP.Domain;

namespace Movies.APP.Features.Movies
{
    public class MovieUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? TotalRevenue { get; set; }

        [Required]
        public int? DirectorId { get; set; }

        [Required]
        public int? GenreId { get; set; }
    }

    public class MovieUpdateHandler : DbService<Movie>,
        IRequestHandler<MovieUpdateRequest, CommandResponse>
    {
        private readonly DbContext _db;

        public MovieUpdateHandler(DbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<CommandResponse> Handle(MovieUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(m => m.Id != request.Id &&
                m.Name == request.Name.Trim(), cancellationToken))
                return Error("Movie with the same name exists!");

            var movieEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (movieEntity is null)
                return Error("Movie not found!");

            if (!await _db.Set<Director>().AnyAsync(d => d.Id == request.DirectorId, cancellationToken))
                return Error("Director not found!");
            if (!await _db.Set<Genre>().AnyAsync(g => g.Id == request.GenreId, cancellationToken))
                return Error("Genre not found!");

            movieEntity.Name = request.Name.Trim();
            movieEntity.ReleaseDate = request.ReleaseDate;
            movieEntity.TotalRevenue = request.TotalRevenue ?? 0;
            movieEntity.DirectorId = request.DirectorId ?? 0;
            movieEntity.GenreId = request.GenreId ?? 0;
            await DbUpdateAsync(movieEntity, cancellationToken);

            return Success(movieEntity.Id, "Movie updated successfully!");
        }
    }
}
