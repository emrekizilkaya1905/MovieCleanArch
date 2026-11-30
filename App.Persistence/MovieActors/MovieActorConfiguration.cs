using App.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistence.MovieActors;

public class MovieActorConfiguration : IEntityTypeConfiguration<MovieActor>
{
    public void Configure(EntityTypeBuilder<MovieActor> builder)
    {
        builder.ToTable("MovieActor");
        builder.HasKey(movieActor => new { movieActor.MovieId, movieActor.ActorId });
        builder.Property(movieActor => movieActor.Role).IsRequired().HasMaxLength(100);
    }
}

