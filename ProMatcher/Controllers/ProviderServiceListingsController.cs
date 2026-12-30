using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.ProviderServiceListings.Commands.CreateProviderServiceListing;
using ProMatcher.Application.Features.ProviderServiceListings.Commands.DeleteProviderServiceListing;
using ProMatcher.Application.Features.ProviderServiceListings.Commands.UpdateProviderServiceListing;
using ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListingById;
using ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListings;
using ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListingsByProviderId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ProviderServiceListingsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ProviderServiceListingsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetProviderServiceListingByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderServiceListingsQuery(pageNumber, pageSize), ct));

    [HttpGet("provider/{providerId:guid}")]
    public async Task<IActionResult> GetByProviderId(Guid providerId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderServiceListingsByProviderIdQuery(providerId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProviderServiceListingModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateProviderServiceListingCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProviderServiceListingModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateProviderServiceListingCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteProviderServiceListingCommand(id), ct));
}
