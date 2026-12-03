using MovieApi.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MovieApi.Data.MovieDetails;

public class MovieDetailConfiguration : IEntityTypeConfiguration<MovieDetail>
{
    public void Configure(EntityTypeBuilder<MovieDetail> builder)
    {
        builder.HasKey(detail => detail.Id);
        builder.Property(detail => detail.Synopsis).IsRequired().HasMaxLength(4000);
        builder.Property(detail => detail.Language).IsRequired().HasMaxLength(100);
        builder.Property(detail => detail.Budget).HasPrecision(18, 2);
        builder.HasOne(detail => detail.Movie)
            .WithOne(movie => movie.Details)
            .HasForeignKey<MovieDetail>(detail => detail.MovieId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

