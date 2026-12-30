using FluentValidation;

namespace ProMatcher.Application.Features.Conversations.Commands.DeleteConversation;

public sealed class DeleteConversationValidator : AbstractValidator<DeleteConversationCommand>
{
    public DeleteConversationValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
