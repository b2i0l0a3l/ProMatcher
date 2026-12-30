using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Notifications.Queries.GetNotificationById;

public sealed record GetNotificationByIdQuery(
    Guid Id
) : IRequest<Result<GetNotificationModel>>;
