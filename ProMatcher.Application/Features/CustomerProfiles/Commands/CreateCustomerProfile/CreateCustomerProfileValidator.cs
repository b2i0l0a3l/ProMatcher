using FluentValidation;

namespace ProMatcher.Application.Features.CustomerProfiles.Commands.CreateCustomerProfile;

public sealed class CreateCustomerProfileValidator : AbstractValidator<CreateCustomerProfileCommand>
{
    public CreateCustomerProfileValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
