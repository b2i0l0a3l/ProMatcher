using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Notifications.Commands.DeleteNotification;

public sealed record DeleteNotificationCommand(
    Guid Id
) : IRequest<Result>;
