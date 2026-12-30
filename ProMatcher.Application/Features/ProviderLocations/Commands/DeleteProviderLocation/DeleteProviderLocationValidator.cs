using FluentValidation;

namespace ProMatcher.Application.Features.ProviderLocations.Commands.DeleteProviderLocation;

public sealed class DeleteProviderLocationValidator : AbstractValidator<DeleteProviderLocationCommand>
{
    public DeleteProviderLocationValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
