using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Notifications.Commands.UpdateNotification;

public sealed class UpdateNotificationHandler : IRequestHandler<UpdateNotificationCommand, Result>
{
    private readonly INotificationRepository _notificationRepository;

    public UpdateNotificationHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateNotificationCommand request,
        CancellationToken cancellationToken)
    {
        return await _notificationRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
