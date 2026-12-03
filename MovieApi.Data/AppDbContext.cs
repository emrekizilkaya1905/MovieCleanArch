using MovieApi.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Genre> Genres { get; set; } = default!;
    public DbSet<Movie> Movies { get; set; } = default!;
    public DbSet<MovieDetail> MovieDetails { get; set; } = default!;
    public DbSet<Actor> Actors { get; set; } = default!;
    public DbSet<Review> Reviews { get; set; } = default!;

    public DbSet<MovieActor> MovieActors { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}




