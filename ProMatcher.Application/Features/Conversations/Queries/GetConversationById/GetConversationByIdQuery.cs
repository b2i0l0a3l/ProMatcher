using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Conversations.Queries.GetConversationById;

public sealed record GetConversationByIdQuery(
    Guid Id
) : IRequest<Result<GetConversationModel>>;
