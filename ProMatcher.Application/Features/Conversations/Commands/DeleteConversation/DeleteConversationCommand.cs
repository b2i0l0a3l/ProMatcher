using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Conversations.Commands.DeleteConversation;

public sealed record DeleteConversationCommand(
    Guid Id
) : IRequest<Result>;
