using FluentValidation;

namespace ProMatcher.Application.Features.Services.Commands.DeleteService;

public sealed class DeleteServiceValidator : AbstractValidator<DeleteServiceCommand>
{
    public DeleteServiceValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
