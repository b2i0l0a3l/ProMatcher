using FluentValidation;

namespace ProMatcher.Application.Features.Messages.Commands.UpdateMessage;

public sealed class UpdateMessageValidator : AbstractValidator<UpdateMessageCommand>
{
    public UpdateMessageValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
