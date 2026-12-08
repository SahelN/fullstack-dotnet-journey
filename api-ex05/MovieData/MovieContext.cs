using Microsoft.EntityFrameworkCore;
using MovieCore.Entities;

namespace MovieData;
public class MovieContext(DbContextOptions<MovieContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies { get; set; } = default!;
    public DbSet<Genre> Genres { get; set; } = default!;
    public DbSet<MovieDetails> MovieDetails { get; set; } = default!;
    public DbSet<Review> Reviews { get; set; } = default!;
    public DbSet<Actor> Actors { get; set; } = default!;
    public DbSet<MovieActor> MovieActors { get; set; } = default!;
    public DbSet<Director> Directors { get; set; } = default!;
    public DbSet<Country> Countries { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MovieActor>(entity =>
        {
            // Composite key
            entity.HasKey(ma => new { ma.MovieId, ma.ActorId });

            // Movie 1:M MovieActor
            entity.HasOne(ma => ma.Movie)
                  .WithMany(m => m.MovieActors)
                  .HasForeignKey(ma => ma.MovieId);

            // Actor 1:M MovieActor
            entity.HasOne(ma => ma.Actor)
                  .WithMany(a => a.MovieActors)
                  .HasForeignKey(ma => ma.ActorId);

            entity.Property(ma => ma.Role)
                  .HasMaxLength(100);
        });

        // Movie M:1 Director
        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Director)
            .WithMany(d => d.Movies)
            .HasForeignKey(m => m.DirectorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Director>()
            .Property(d => d.Name)
            .HasMaxLength(100);

        // Movie M:1 Country
        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Country)
            .WithMany(c => c.Movies)
            .HasForeignKey(m => m.CountryId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Country>()
            .Property(c => c.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<MovieDetails>()
            .Property(md => md.Budget)
            .HasPrecision(18,2);

        // Movie M:1 Genre (required). Restrict: a genre that is used cannot be deleted.
        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Genre)
            .WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}