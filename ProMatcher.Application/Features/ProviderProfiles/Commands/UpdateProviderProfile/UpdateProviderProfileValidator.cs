using FluentValidation;

namespace ProMatcher.Application.Features.ProviderProfiles.Commands.UpdateProviderProfile;

public sealed class UpdateProviderProfileValidator : AbstractValidator<UpdateProviderProfileCommand>
{
    public UpdateProviderProfileValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
