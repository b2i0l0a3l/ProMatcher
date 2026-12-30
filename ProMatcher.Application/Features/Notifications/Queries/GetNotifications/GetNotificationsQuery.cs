using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Notifications.Queries.GetNotifications;

public sealed record GetNotificationsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetNotificationModel>>>;
