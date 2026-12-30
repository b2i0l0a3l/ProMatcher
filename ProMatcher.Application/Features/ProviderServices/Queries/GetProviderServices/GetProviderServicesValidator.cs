using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServices;

public sealed class GetProviderServicesValidator : AbstractValidator<GetProviderServicesQuery>
{
    public GetProviderServicesValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
