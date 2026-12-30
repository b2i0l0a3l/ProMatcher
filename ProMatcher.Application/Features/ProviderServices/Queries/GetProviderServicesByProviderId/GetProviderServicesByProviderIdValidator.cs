using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServicesByProviderId;

public sealed class GetProviderServicesByProviderIdValidator : AbstractValidator<GetProviderServicesByProviderIdQuery>
{
    public GetProviderServicesByProviderIdValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
