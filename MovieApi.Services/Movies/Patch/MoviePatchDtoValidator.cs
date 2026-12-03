using FluentValidation;
using MovieApi.Core.DTOs.Movies.Patch;

namespace MovieApi.Services.Movies.Patch;

public class MoviePatchDtoValidator : AbstractValidator<MoviePatchDto>
{
    public MoviePatchDtoValidator()
    {
        RuleFor(movie => movie.Title).NotEmpty().MaximumLength(200);
        RuleFor(movie => movie.Year).InclusiveBetween(1, 9999);
        RuleFor(movie => movie.GenreId).GreaterThan(0);
        RuleFor(movie => movie.Duration).GreaterThan(0);
        RuleFor(movie => movie.Details).NotNull();
        When(movie => movie.Details is not null, () =>
        {
            RuleFor(movie => movie.Details.Synopsis).NotNull().MaximumLength(4000);
            RuleFor(movie => movie.Details.Language).NotNull().MaximumLength(100);
            RuleFor(movie => movie.Details.Budget).GreaterThanOrEqualTo(0).PrecisionScale(18, 2, true);
        });
    }
}