using FluentValidation;

namespace ProMatcher.Application.Features.CustomerProfiles.Commands.DeleteCustomerProfile;

public sealed class DeleteCustomerProfileValidator : AbstractValidator<DeleteCustomerProfileCommand>
{
    public DeleteCustomerProfileValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
