using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Conversations.Commands.CreateConversation;

public sealed record CreateConversationCommand(
    CreateConversationModel Model
) : IRequest<Result<Guid>>;
