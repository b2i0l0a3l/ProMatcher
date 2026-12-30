using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Commands.CreateMessage;

public sealed class CreateMessageHandler : IRequestHandler<CreateMessageCommand, Result<Guid>>
{
    private readonly IMessageRepository _messageRepository;

    public CreateMessageHandler(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateMessageCommand request,
        CancellationToken cancellationToken)
    {
        return await _messageRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
