using FluentValidation;

namespace ProMatcher.Application.Features.ProviderOffers.Commands.DeleteProviderOffer;

public sealed class DeleteProviderOfferValidator : AbstractValidator<DeleteProviderOfferCommand>
{
    public DeleteProviderOfferValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
