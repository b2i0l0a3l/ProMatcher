using FluentValidation;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffersByRequestId;

public sealed class GetProviderOffersByRequestIdValidator : AbstractValidator<GetProviderOffersByRequestIdQuery>
{
    public GetProviderOffersByRequestIdValidator()
    {
        RuleFor(x => x.RequestId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
