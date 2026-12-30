using FluentValidation;

namespace ProMatcher.Application.Features.ServiceRequests.Commands.DeleteServiceRequest;

public sealed class DeleteServiceRequestValidator : AbstractValidator<DeleteServiceRequestCommand>
{
    public DeleteServiceRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
