using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.Notifications.Commands.CreateNotification;
using ProMatcher.Application.Features.Notifications.Commands.DeleteNotification;
using ProMatcher.Application.Features.Notifications.Commands.UpdateNotification;
using ProMatcher.Application.Features.Notifications.Queries.GetNotificationById;
using ProMatcher.Application.Features.Notifications.Queries.GetNotifications;
using ProMatcher.Application.Features.Notifications.Queries.GetNotificationsByUserId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class NotificationsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetNotificationByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetNotificationsQuery(pageNumber, pageSize), ct));

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetNotificationsByUserIdQuery(userId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNotificationModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateNotificationCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateNotificationModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateNotificationCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteNotificationCommand(id), ct));
}
