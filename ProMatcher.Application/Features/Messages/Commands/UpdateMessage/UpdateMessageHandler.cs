using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Commands.UpdateMessage;

public sealed class UpdateMessageHandler : IRequestHandler<UpdateMessageCommand, Result>
{
    private readonly IMessageRepository _messageRepository;

    public UpdateMessageHandler(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateMessageCommand request,
        CancellationToken cancellationToken)
    {
        return await _messageRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
