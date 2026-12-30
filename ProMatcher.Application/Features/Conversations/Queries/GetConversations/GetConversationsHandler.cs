using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Conversations.Queries.GetConversations;

public sealed class GetConversationsHandler : IRequestHandler<GetConversationsQuery, Result<PagedResult<GetConversationModel>>>
{
    private readonly IConversationRepository _conversationRepository;

    public GetConversationsHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async ValueTask<Result<PagedResult<GetConversationModel>>> Handle(
        GetConversationsQuery request,
        CancellationToken cancellationToken)
    {
        return await _conversationRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
