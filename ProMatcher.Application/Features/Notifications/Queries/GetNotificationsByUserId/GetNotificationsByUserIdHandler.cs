using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Notifications.Queries.GetNotificationsByUserId;

public sealed class GetNotificationsByUserIdHandler : IRequestHandler<GetNotificationsByUserIdQuery, Result<PagedResult<GetNotificationModel>>>
{
    private readonly INotificationRepository _notificationRepository;

    public GetNotificationsByUserIdHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async ValueTask<Result<PagedResult<GetNotificationModel>>> Handle(
        GetNotificationsByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _notificationRepository.GetByUserIdAsync(
            request.UserId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
