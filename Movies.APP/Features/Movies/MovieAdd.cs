using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Movies.APP.Domain;

namespace Movies.APP.Features.Movies
{
    public class MovieAddRequest : Record, IRequest<CommandResponse>
    {
        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(100, ErrorMessage = "{0} must be maximum {1} characters!")]
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? TotalRevenue { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        public int? DirectorId { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        public int? GenreId { get; set; }
    }

    public class MovieAddHandler : DbService<Movie>,
        IRequestHandler<MovieAddRequest, CommandResponse>
    {
        private readonly DbContext _db;

        public MovieAddHandler(DbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<CommandResponse> Handle(
            MovieAddRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(m =>
                m.Name == request.Name.Trim(), cancellationToken
            ))
                return Error("Movie with the same name exists!");

            if (!await _db.Set<Director>().AnyAsync(d => d.Id == request.DirectorId, cancellationToken))
                return Error("Director not found!");
            if (!await _db.Set<Genre>().AnyAsync(g => g.Id == request.GenreId, cancellationToken))
                return Error("Genre not found!");

            var movieEntity = new Movie
            {
                Name = request.Name.Trim(),
                ReleaseDate = request.ReleaseDate,
                TotalRevenue = request.TotalRevenue ?? 0,
                DirectorId = request.DirectorId ?? 0,
                GenreId = request.GenreId ?? 0
            };
            await DbAddAsync(movieEntity, cancellationToken);

            return Success(movieEntity.Id, "Movie created successfully.");
        }
    }
}
