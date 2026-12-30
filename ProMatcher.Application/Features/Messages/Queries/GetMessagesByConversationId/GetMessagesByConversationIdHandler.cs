using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Queries.GetMessagesByConversationId;

public sealed class GetMessagesByConversationIdHandler : IRequestHandler<GetMessagesByConversationIdQuery, Result<PagedResult<GetMessageModel>>>
{
    private readonly IMessageRepository _messageRepository;

    public GetMessagesByConversationIdHandler(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async ValueTask<Result<PagedResult<GetMessageModel>>> Handle(
        GetMessagesByConversationIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _messageRepository.GetByConversationIdAsync(
            request.ConversationId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
