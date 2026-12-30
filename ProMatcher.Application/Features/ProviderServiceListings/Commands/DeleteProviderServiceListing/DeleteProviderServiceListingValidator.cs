using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServiceListings.Commands.DeleteProviderServiceListing;

public sealed class DeleteProviderServiceListingValidator : AbstractValidator<DeleteProviderServiceListingCommand>
{
    public DeleteProviderServiceListingValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
