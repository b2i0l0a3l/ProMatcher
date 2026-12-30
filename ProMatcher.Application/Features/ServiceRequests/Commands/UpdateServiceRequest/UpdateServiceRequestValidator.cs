using FluentValidation;

namespace ProMatcher.Application.Features.ServiceRequests.Commands.UpdateServiceRequest;

public sealed class UpdateServiceRequestValidator : AbstractValidator<UpdateServiceRequestCommand>
{
    public UpdateServiceRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
