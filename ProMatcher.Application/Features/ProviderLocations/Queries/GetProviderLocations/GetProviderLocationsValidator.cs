using FluentValidation;

namespace ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocations;

public sealed class GetProviderLocationsValidator : AbstractValidator<GetProviderLocationsQuery>
{
    public GetProviderLocationsValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
