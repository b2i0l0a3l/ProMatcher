using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Notifications.Commands.UpdateNotification;

public sealed record UpdateNotificationCommand(
    Guid Id,
    UpdateNotificationModel Model
) : IRequest<Result>;
