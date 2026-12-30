using FluentValidation;

namespace ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocationsByProviderId;

public sealed class GetProviderLocationsByProviderIdValidator : AbstractValidator<GetProviderLocationsByProviderIdQuery>
{
    public GetProviderLocationsByProviderIdValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
