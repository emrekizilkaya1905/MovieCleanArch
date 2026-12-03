using MovieApi.Core.DTOs.Actors.Create;
using MovieApi.Core.Entities;
using FluentValidation;

namespace MovieApi.Services.Actors.Create;

public class ActorCreateDtoValidator : AbstractValidator<ActorCreateDto>
{
    public ActorCreateDtoValidator()
    {
        RuleFor(actor => actor.Name).NotEmpty().MaximumLength(200);
        RuleFor(actor => actor.BirthYear).GreaterThan(0)
            .LessThanOrEqualTo(_ => DateTime.UtcNow.Year);
    }
}

