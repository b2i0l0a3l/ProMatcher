using FluentValidation;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffersByProviderId;

public sealed class GetProviderOffersByProviderIdValidator : AbstractValidator<GetProviderOffersByProviderIdQuery>
{
    public GetProviderOffersByProviderIdValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
