using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Conversations.Commands.DeleteConversation;

public sealed class DeleteConversationHandler : IRequestHandler<DeleteConversationCommand, Result>
{
    private readonly IConversationRepository _conversationRepository;

    public DeleteConversationHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteConversationCommand request,
        CancellationToken cancellationToken)
    {
        return await _conversationRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
