using MovieApi.Core.DTOs.Actors.Update;
using MovieApi.Core.Entities;
using FluentValidation;

namespace MovieApi.Services.Actors.Update;

public class ActorUpdateDtoValidator : AbstractValidator<ActorUpdateDto>
{
    public ActorUpdateDtoValidator()
    {
        RuleFor(actor => actor.Name).NotEmpty().MaximumLength(200);
        RuleFor(actor => actor.BirthYear).GreaterThan(0)
            .LessThanOrEqualTo(_ => DateTime.UtcNow.Year);
    }
}

