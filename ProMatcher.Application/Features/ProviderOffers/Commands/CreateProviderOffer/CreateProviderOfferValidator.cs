using FluentValidation;

namespace ProMatcher.Application.Features.ProviderOffers.Commands.CreateProviderOffer;

public sealed class CreateProviderOfferValidator : AbstractValidator<CreateProviderOfferCommand>
{
    public CreateProviderOfferValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
