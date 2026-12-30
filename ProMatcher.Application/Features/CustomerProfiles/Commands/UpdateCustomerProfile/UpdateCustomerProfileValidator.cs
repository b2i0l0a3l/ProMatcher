using FluentValidation;

namespace ProMatcher.Application.Features.CustomerProfiles.Commands.UpdateCustomerProfile;

public sealed class UpdateCustomerProfileValidator : AbstractValidator<UpdateCustomerProfileCommand>
{
    public UpdateCustomerProfileValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
