using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Notifications.Queries.GetNotificationById;

public sealed class GetNotificationByIdHandler : IRequestHandler<GetNotificationByIdQuery, Result<GetNotificationModel>>
{
    private readonly INotificationRepository _notificationRepository;

    public GetNotificationByIdHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async ValueTask<Result<GetNotificationModel>> Handle(
        GetNotificationByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _notificationRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
