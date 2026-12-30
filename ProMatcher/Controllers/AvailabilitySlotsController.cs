using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.AvailabilitySlots.Commands.CreateAvailabilitySlot;
using ProMatcher.Application.Features.AvailabilitySlots.Commands.DeleteAvailabilitySlot;
using ProMatcher.Application.Features.AvailabilitySlots.Commands.UpdateAvailabilitySlot;
using ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlotById;
using ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlots;
using ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlotsByProviderId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class AvailabilitySlotsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public AvailabilitySlotsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetAvailabilitySlotByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetAvailabilitySlotsQuery(pageNumber, pageSize), ct));

    [HttpGet("provider/{providerId:guid}")]
    public async Task<IActionResult> GetByProviderId(Guid providerId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetAvailabilitySlotsByProviderIdQuery(providerId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAvailabilitySlotModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateAvailabilitySlotCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAvailabilitySlotModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateAvailabilitySlotCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteAvailabilitySlotCommand(id), ct));
}
