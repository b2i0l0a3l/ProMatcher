using FluentValidation;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviewsByProviderId;

public sealed class GetReviewsByProviderIdValidator : AbstractValidator<GetReviewsByProviderIdQuery>
{
    public GetReviewsByProviderIdValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
