using FluentValidation;

namespace ProMatcher.Application.Features.ServiceRequests.Commands.CreateServiceRequest;

public sealed class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequestCommand>
{
    public CreateServiceRequestValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
