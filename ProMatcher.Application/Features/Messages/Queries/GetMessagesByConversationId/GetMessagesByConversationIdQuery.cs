using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Queries.GetMessagesByConversationId;

public sealed record GetMessagesByConversationIdQuery(
    Guid ConversationId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetMessageModel>>>;
