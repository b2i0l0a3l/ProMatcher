using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.Conversations.Commands.CreateConversation;
using ProMatcher.Application.Features.Conversations.Commands.DeleteConversation;
using ProMatcher.Application.Features.Conversations.Queries.GetConversationById;
using ProMatcher.Application.Features.Conversations.Queries.GetConversations;
using ProMatcher.Application.Features.Conversations.Queries.GetConversationsByRequestId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ConversationsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ConversationsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetConversationByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetConversationsQuery(pageNumber, pageSize), ct));

    [HttpGet("request/{requestId:guid}")]
    public async Task<IActionResult> GetByRequestId(Guid requestId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetConversationsByRequestIdQuery(requestId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateConversationModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateConversationCommand(model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteConversationCommand(id), ct));
}
