using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Commands.UpdateMessage;

public sealed record UpdateMessageCommand(
    Guid Id,
    UpdateMessageModel Model
) : IRequest<Result>;
