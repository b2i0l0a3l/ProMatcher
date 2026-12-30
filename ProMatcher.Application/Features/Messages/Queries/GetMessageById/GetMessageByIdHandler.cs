using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Queries.GetMessageById;

public sealed class GetMessageByIdHandler : IRequestHandler<GetMessageByIdQuery, Result<GetMessageModel>>
{
    private readonly IMessageRepository _messageRepository;

    public GetMessageByIdHandler(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async ValueTask<Result<GetMessageModel>> Handle(
        GetMessageByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _messageRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
