using FluentValidation;

namespace ProMatcher.Application.Features.ProviderProfiles.Queries.GetProviderProfiles;

public sealed class GetProviderProfilesValidator : AbstractValidator<GetProviderProfilesQuery>
{
    public GetProviderProfilesValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
