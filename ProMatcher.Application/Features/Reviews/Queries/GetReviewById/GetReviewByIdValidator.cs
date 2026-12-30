using FluentValidation;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviewById;

public sealed class GetReviewByIdValidator : AbstractValidator<GetReviewByIdQuery>
{
    public GetReviewByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
