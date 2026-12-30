using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListingsByProviderId;

public sealed class GetProviderServiceListingsByProviderIdValidator : AbstractValidator<GetProviderServiceListingsByProviderIdQuery>
{
    public GetProviderServiceListingsByProviderIdValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
