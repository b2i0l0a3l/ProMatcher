using FluentValidation;

namespace ProMatcher.Application.Features.Reviews.Commands.CreateReview;

public sealed class CreateReviewValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
