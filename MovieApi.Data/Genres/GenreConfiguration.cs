using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieApi.Core.Entities;
namespace MovieApi.Data.Genres;
public class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.HasKey(genre => genre.Id);
        builder.Property(genre => genre.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(genre => genre.Name).IsUnique();
    }
}