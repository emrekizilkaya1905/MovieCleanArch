using MovieApi.Core.DTOs.Reviews.Create;
using MovieApi.Core.Entities;
using FluentValidation;

namespace MovieApi.Services.Reviews.Create;

public class ReviewCreateDtoValidator : AbstractValidator<ReviewCreateDto>
{
    public ReviewCreateDtoValidator()
    {
        RuleFor(review => review.ReviewerName).NotEmpty().MaximumLength(200);
        RuleFor(review => review.Comment).NotEmpty().MaximumLength(2000);
        RuleFor(review => review.Rating).InclusiveBetween(1, 5);
    }
}

