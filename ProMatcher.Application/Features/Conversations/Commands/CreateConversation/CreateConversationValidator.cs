using FluentValidation;

namespace ProMatcher.Application.Features.Conversations.Commands.CreateConversation;

public sealed class CreateConversationValidator : AbstractValidator<CreateConversationCommand>
{
    public CreateConversationValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
