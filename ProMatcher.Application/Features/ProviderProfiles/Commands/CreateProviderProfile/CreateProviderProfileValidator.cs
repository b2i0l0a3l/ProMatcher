using FluentValidation;

namespace ProMatcher.Application.Features.ProviderProfiles.Commands.CreateProviderProfile;

public sealed class CreateProviderProfileValidator : AbstractValidator<CreateProviderProfileCommand>
{
    public CreateProviderProfileValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
