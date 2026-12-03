using MovieApi.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MovieApi.Data.Actors;

public class ActorConfiguration : IEntityTypeConfiguration<Actor>
{
    public void Configure(EntityTypeBuilder<Actor> builder)
    {
        builder.HasKey(actor => actor.Id);
        builder.Property(actor => actor.Name).IsRequired().HasMaxLength(200);
        builder.Property(actor => actor.BirthYear).IsRequired();
    }
}

