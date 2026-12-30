using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServiceListings.Commands.UpdateProviderServiceListing;

public sealed class UpdateProviderServiceListingValidator : AbstractValidator<UpdateProviderServiceListingCommand>
{
    public UpdateProviderServiceListingValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
