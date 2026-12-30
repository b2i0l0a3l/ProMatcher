using FluentValidation;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffers;

public sealed class GetProviderOffersValidator : AbstractValidator<GetProviderOffersQuery>
{
    public GetProviderOffersValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
