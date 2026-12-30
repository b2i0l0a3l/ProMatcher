using FluentValidation;

namespace ProMatcher.Application.Features.Messages.Commands.CreateMessage;

public sealed class CreateMessageValidator : AbstractValidator<CreateMessageCommand>
{
    public CreateMessageValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
