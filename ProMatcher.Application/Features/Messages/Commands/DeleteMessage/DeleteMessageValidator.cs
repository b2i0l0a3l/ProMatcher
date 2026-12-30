using FluentValidation;

namespace ProMatcher.Application.Features.Messages.Commands.DeleteMessage;

public sealed class DeleteMessageValidator : AbstractValidator<DeleteMessageCommand>
{
    public DeleteMessageValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
