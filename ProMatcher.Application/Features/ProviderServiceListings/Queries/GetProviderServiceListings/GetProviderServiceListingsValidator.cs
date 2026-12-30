using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListings;

public sealed class GetProviderServiceListingsValidator : AbstractValidator<GetProviderServiceListingsQuery>
{
    public GetProviderServiceListingsValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
