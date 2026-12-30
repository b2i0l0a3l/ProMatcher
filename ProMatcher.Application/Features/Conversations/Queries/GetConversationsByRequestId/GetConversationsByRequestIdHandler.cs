using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Conversations.Queries.GetConversationsByRequestId;

public sealed class GetConversationsByRequestIdHandler : IRequestHandler<GetConversationsByRequestIdQuery, Result<PagedResult<GetConversationModel>>>
{
    private readonly IConversationRepository _conversationRepository;

    public GetConversationsByRequestIdHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async ValueTask<Result<PagedResult<GetConversationModel>>> Handle(
        GetConversationsByRequestIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _conversationRepository.GetByRequestIdAsync(
            request.RequestId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
