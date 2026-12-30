using FluentValidation;

namespace ProMatcher.Application.Features.CustomerProfiles.Queries.GetCustomerProfiles;

public sealed class GetCustomerProfilesValidator : AbstractValidator<GetCustomerProfilesQuery>
{
    public GetCustomerProfilesValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
