using MovieApi.Core.DTOs.Movies.Create;
using MovieApi.Core.Entities;
using FluentValidation;

namespace MovieApi.Services.Movies.Create;

public class MovieCreateDtoValidator : AbstractValidator<MovieCreateDto>
{
    public MovieCreateDtoValidator()
    {
        RuleFor(movie => movie.Title).NotEmpty().MaximumLength(200);
        RuleFor(movie => movie.Genre).NotEmpty().MaximumLength(100);
        RuleFor(movie => movie.Year).InclusiveBetween(1, 9999);
        RuleFor(movie => movie.Duration).GreaterThan(0);
    }
}

