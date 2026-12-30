using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Notifications.Commands.DeleteNotification;

public sealed class DeleteNotificationHandler : IRequestHandler<DeleteNotificationCommand, Result>
{
    private readonly INotificationRepository _notificationRepository;

    public DeleteNotificationHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteNotificationCommand request,
        CancellationToken cancellationToken)
    {
        return await _notificationRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
