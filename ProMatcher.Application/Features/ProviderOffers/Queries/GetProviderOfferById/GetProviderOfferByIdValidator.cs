using FluentValidation;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOfferById;

public sealed class GetProviderOfferByIdValidator : AbstractValidator<GetProviderOfferByIdQuery>
{
    public GetProviderOfferByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
