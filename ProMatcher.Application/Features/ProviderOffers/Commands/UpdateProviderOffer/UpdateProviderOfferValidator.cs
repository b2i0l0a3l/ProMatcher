using FluentValidation;

namespace ProMatcher.Application.Features.ProviderOffers.Commands.UpdateProviderOffer;

public sealed class UpdateProviderOfferValidator : AbstractValidator<UpdateProviderOfferCommand>
{
    public UpdateProviderOfferValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
