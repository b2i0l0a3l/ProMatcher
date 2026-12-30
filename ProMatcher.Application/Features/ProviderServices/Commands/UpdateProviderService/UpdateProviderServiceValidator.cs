using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServices.Commands.UpdateProviderService;

public sealed class UpdateProviderServiceValidator : AbstractValidator<UpdateProviderServiceCommand>
{
    public UpdateProviderServiceValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.ServiceId).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
