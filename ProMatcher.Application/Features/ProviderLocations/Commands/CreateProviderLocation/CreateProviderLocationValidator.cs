using FluentValidation;

namespace ProMatcher.Application.Features.ProviderLocations.Commands.CreateProviderLocation;

public sealed class CreateProviderLocationValidator : AbstractValidator<CreateProviderLocationCommand>
{
    public CreateProviderLocationValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
