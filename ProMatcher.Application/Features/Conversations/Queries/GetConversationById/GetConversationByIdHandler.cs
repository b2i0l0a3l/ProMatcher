using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Conversations.Queries.GetConversationById;

public sealed class GetConversationByIdHandler : IRequestHandler<GetConversationByIdQuery, Result<GetConversationModel>>
{
    private readonly IConversationRepository _conversationRepository;

    public GetConversationByIdHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async ValueTask<Result<GetConversationModel>> Handle(
        GetConversationByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _conversationRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
