using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Conversations.Commands.CreateConversation;

public sealed class CreateConversationHandler : IRequestHandler<CreateConversationCommand, Result<Guid>>
{
    private readonly IConversationRepository _conversationRepository;

    public CreateConversationHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateConversationCommand request,
        CancellationToken cancellationToken)
    {
        return await _conversationRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
