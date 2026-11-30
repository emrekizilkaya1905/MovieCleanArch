using FluentValidation;

namespace App.Application.Actors.AddToMovie;

public class AddActorToMovieDtoValidator : AbstractValidator<AddActorToMovieDto>
{
    public AddActorToMovieDtoValidator()
    {
        RuleFor(request => request.Role).NotEmpty().MaximumLength(100);
    }
}

