using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.ProviderLocations.Commands.CreateProviderLocation;
using ProMatcher.Application.Features.ProviderLocations.Commands.DeleteProviderLocation;
using ProMatcher.Application.Features.ProviderLocations.Commands.UpdateProviderLocation;
using ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocationById;
using ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocations;
using ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocationsByProviderId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ProviderLocationsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ProviderLocationsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetProviderLocationByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderLocationsQuery(pageNumber, pageSize), ct));

    [HttpGet("provider/{providerId:guid}")]
    public async Task<IActionResult> GetByProviderId(Guid providerId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderLocationsByProviderIdQuery(providerId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProviderLocationModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateProviderLocationCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProviderLocationModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateProviderLocationCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteProviderLocationCommand(id), ct));
}
