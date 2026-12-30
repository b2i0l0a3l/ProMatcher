using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Commands.DeleteMessage;

public sealed class DeleteMessageHandler : IRequestHandler<DeleteMessageCommand, Result>
{
    private readonly IMessageRepository _messageRepository;

    public DeleteMessageHandler(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteMessageCommand request,
        CancellationToken cancellationToken)
    {
        return await _messageRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
