using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Notifications.Commands.CreateNotification;

public sealed record CreateNotificationCommand(
    CreateNotificationModel Model
) : IRequest<Result<Guid>>;
