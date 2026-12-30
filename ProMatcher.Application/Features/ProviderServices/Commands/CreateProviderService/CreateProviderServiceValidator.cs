using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServices.Commands.CreateProviderService;

public sealed class CreateProviderServiceValidator : AbstractValidator<CreateProviderServiceCommand>
{
    public CreateProviderServiceValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
