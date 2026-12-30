using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.ProviderOffers.Commands.CreateProviderOffer;
using ProMatcher.Application.Features.ProviderOffers.Commands.DeleteProviderOffer;
using ProMatcher.Application.Features.ProviderOffers.Commands.UpdateProviderOffer;
using ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOfferById;
using ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffers;
using ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffersByProviderId;
using ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffersByRequestId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ProviderOffersController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ProviderOffersController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetProviderOfferByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderOffersQuery(pageNumber, pageSize), ct));

    [HttpGet("request/{requestId:guid}")]
    public async Task<IActionResult> GetByRequestId(Guid requestId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderOffersByRequestIdQuery(requestId, pageNumber, pageSize), ct));

    [HttpGet("provider/{providerId:guid}")]
    public async Task<IActionResult> GetByProviderId(Guid providerId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderOffersByProviderIdQuery(providerId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProviderOfferModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateProviderOfferCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProviderOfferModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateProviderOfferCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteProviderOfferCommand(id), ct));
}
