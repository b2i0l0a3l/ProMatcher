using FluentValidation;

namespace ProMatcher.Application.Features.ProviderLocations.Commands.UpdateProviderLocation;

public sealed class UpdateProviderLocationValidator : AbstractValidator<UpdateProviderLocationCommand>
{
    public UpdateProviderLocationValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
