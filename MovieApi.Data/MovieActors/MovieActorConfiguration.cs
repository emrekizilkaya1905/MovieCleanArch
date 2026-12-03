using MovieApi.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MovieApi.Data.MovieActors;

public class MovieActorConfiguration : IEntityTypeConfiguration<MovieActor>
{
    public void Configure(EntityTypeBuilder<MovieActor> builder)
    {
        builder.ToTable("MovieActor");
        builder.HasKey(movieActor => new { movieActor.MovieId, movieActor.ActorId });
        builder.Property(movieActor => movieActor.Role).IsRequired().HasMaxLength(100);
    }
}

