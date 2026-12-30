using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServiceListings.Commands.CreateProviderServiceListing;

public sealed class CreateProviderServiceListingValidator : AbstractValidator<CreateProviderServiceListingCommand>
{
    public CreateProviderServiceListingValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
