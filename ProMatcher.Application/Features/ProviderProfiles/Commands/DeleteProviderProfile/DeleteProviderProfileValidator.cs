using FluentValidation;

namespace ProMatcher.Application.Features.ProviderProfiles.Commands.DeleteProviderProfile;

public sealed class DeleteProviderProfileValidator : AbstractValidator<DeleteProviderProfileCommand>
{
    public DeleteProviderProfileValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
