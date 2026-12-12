using Microsoft.EntityFrameworkCore;

namespace Movies.APP.Domain
{
    public class MoviesDb : DbContext
    {
        public DbSet<Movie> Movies { get; set; }

        public DbSet<Director> Directors { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public MoviesDb(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>()
                .HasOne(movieEntity => movieEntity.Director)
                .WithMany(directorEntity => directorEntity.Movies)
                .HasForeignKey(movieEntity => movieEntity.DirectorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Movie>()
                .HasOne(movieEntity => movieEntity.Genre)
                .WithMany(genreEntity => genreEntity.Movies)
                .HasForeignKey(movieEntity => movieEntity.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
