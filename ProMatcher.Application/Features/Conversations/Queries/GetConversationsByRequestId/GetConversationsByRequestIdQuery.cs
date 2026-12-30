using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Conversations.Queries.GetConversationsByRequestId;

public sealed record GetConversationsByRequestIdQuery(
    Guid RequestId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetConversationModel>>>;
