using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServices.Commands.DeleteProviderService;

public sealed class DeleteProviderServiceValidator : AbstractValidator<DeleteProviderServiceCommand>
{
    public DeleteProviderServiceValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.ServiceId).NotEmpty();
    }
}
