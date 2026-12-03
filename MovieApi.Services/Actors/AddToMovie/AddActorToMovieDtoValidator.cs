using MovieApi.Core.DTOs.Actors.AddToMovie;
using FluentValidation;

namespace MovieApi.Services.Actors.AddToMovie;

public class AddActorToMovieDtoValidator : AbstractValidator<AddActorToMovieDto>
{
    public AddActorToMovieDtoValidator()
    {
        RuleFor(request => request.Role).NotEmpty().MaximumLength(100);
    }
}

