using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.ServiceRequests.Commands.CreateServiceRequest;
using ProMatcher.Application.Features.ServiceRequests.Commands.DeleteServiceRequest;
using ProMatcher.Application.Features.ServiceRequests.Commands.UpdateServiceRequest;
using ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequestById;
using ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequests;
using ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequestsByCustomerId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ServiceRequestsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ServiceRequestsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetServiceRequestByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetServiceRequestsQuery(pageNumber, pageSize), ct));

    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetByCustomerId(Guid customerId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetServiceRequestsByCustomerIdQuery(customerId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServiceRequestModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateServiceRequestCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServiceRequestModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateServiceRequestCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteServiceRequestCommand(id), ct));
}
