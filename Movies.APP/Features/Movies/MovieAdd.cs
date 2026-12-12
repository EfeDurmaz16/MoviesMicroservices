using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Movies.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Movies.APP.Features.Movies
{
    public class MovieAddRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalRevenue { get; set; }
        public int DirectorId { get; set; }
        public int GenreId { get; set; }
    }

    public class MovieAddHandler : DbService<Movie>, IRequestHandler<MovieAddRequest, CommandResponse>
    {
        private readonly DbContext _db;

        public MovieAddHandler(DbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<CommandResponse> Handle(MovieAddRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(m => m.Name == request.Name.Trim(), cancellationToken))
                return Error("Movie with the same name already exists!");
            if (!await _db.Set<Director>().AnyAsync(d => d.Id == request.DirectorId, cancellationToken))
                return Error("Director not found!");
            if (!await _db.Set<Genre>().AnyAsync(g => g.Id == request.GenreId, cancellationToken))
                return Error("Genre not found!");
            var entity = new Movie
            {
                Name = request.Name.Trim(),
                ReleaseDate = request.ReleaseDate,
                TotalRevenue = request.TotalRevenue,
                DirectorId = request.DirectorId,
                GenreId = request.GenreId
            };
            await DbAddAsync(entity, cancellationToken);
            return Success(entity.Id, "Movie added successfully.");
        }
    }
}
