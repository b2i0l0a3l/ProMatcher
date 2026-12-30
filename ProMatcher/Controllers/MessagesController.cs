using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.Messages.Commands.CreateMessage;
using ProMatcher.Application.Features.Messages.Commands.DeleteMessage;
using ProMatcher.Application.Features.Messages.Commands.UpdateMessage;
using ProMatcher.Application.Features.Messages.Queries.GetMessageById;
using ProMatcher.Application.Features.Messages.Queries.GetMessages;
using ProMatcher.Application.Features.Messages.Queries.GetMessagesByConversationId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class MessagesController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public MessagesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetMessageByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetMessagesQuery(pageNumber, pageSize), ct));

    [HttpGet("conversation/{conversationId:guid}")]
    public async Task<IActionResult> GetByConversationId(Guid conversationId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetMessagesByConversationIdQuery(conversationId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMessageModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateMessageCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMessageModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateMessageCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteMessageCommand(id), ct));
}
