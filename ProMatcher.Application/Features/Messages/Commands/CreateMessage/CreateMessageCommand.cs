using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Commands.CreateMessage;

public sealed record CreateMessageCommand(
    CreateMessageModel Model
) : IRequest<Result<Guid>>;
