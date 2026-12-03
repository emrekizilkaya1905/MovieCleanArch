using MovieApi.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MovieApi.Data.Movies;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.HasKey(movie => movie.Id);
        builder.Property(movie => movie.Title).IsRequired().HasMaxLength(200);
        builder.HasOne(movie => movie.Genre).WithMany(genre => genre.Movies).HasForeignKey(movie => movie.GenreId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(movie => movie.Year).IsRequired();
        builder.Property(movie => movie.Duration).IsRequired();

        builder.HasMany(movie => movie.Actors)
            .WithMany(actor => actor.Movies)
            .UsingEntity<MovieActor>(
                join => join.HasOne(movieActor => movieActor.Actor)
                    .WithMany(actor => actor.MovieActors)
                    .HasForeignKey(movieActor => movieActor.ActorId)
                    .OnDelete(DeleteBehavior.Cascade),
                join => join.HasOne(movieActor => movieActor.Movie)
                    .WithMany(movie => movie.MovieActors)
                    .HasForeignKey(movieActor => movieActor.MovieId)
                    .OnDelete(DeleteBehavior.Cascade));
    }
}

