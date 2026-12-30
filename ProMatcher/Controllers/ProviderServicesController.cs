using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.ProviderServices.Commands.CreateProviderService;
using ProMatcher.Application.Features.ProviderServices.Commands.DeleteProviderService;
using ProMatcher.Application.Features.ProviderServices.Commands.UpdateProviderService;
using ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServiceById;
using ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServices;
using ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServicesByProviderId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ProviderServicesController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ProviderServicesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{providerId:guid}/{serviceId:guid}")]
    public async Task<IActionResult> GetById(Guid providerId, Guid serviceId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetProviderServiceByIdQuery(providerId, serviceId), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderServicesQuery(pageNumber, pageSize), ct));

    [HttpGet("provider/{providerId:guid}")]
    public async Task<IActionResult> GetByProviderId(Guid providerId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderServicesByProviderIdQuery(providerId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProviderServiceModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateProviderServiceCommand(model), ct));

    [HttpPut("{providerId:guid}/{serviceId:guid}")]
    public async Task<IActionResult> Update(Guid providerId, Guid serviceId, [FromBody] UpdateProviderServiceModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateProviderServiceCommand(providerId, serviceId, model), ct));

    [HttpDelete("{providerId:guid}/{serviceId:guid}")]
    public async Task<IActionResult> Delete(Guid providerId, Guid serviceId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteProviderServiceCommand(providerId, serviceId), ct));
}
