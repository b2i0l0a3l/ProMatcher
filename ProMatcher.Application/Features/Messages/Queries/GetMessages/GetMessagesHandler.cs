using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Queries.GetMessages;

public sealed class GetMessagesHandler : IRequestHandler<GetMessagesQuery, Result<PagedResult<GetMessageModel>>>
{
    private readonly IMessageRepository _messageRepository;

    public GetMessagesHandler(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async ValueTask<Result<PagedResult<GetMessageModel>>> Handle(
        GetMessagesQuery request,
        CancellationToken cancellationToken)
    {
        return await _messageRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
