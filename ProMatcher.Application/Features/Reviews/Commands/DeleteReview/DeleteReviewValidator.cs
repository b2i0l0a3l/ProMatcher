using FluentValidation;

namespace ProMatcher.Application.Features.Reviews.Commands.DeleteReview;

public sealed class DeleteReviewValidator : AbstractValidator<DeleteReviewCommand>
{
    public DeleteReviewValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
