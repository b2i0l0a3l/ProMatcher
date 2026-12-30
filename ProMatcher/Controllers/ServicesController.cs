using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.Services.Commands.CreateService;
using ProMatcher.Application.Features.Services.Commands.DeleteService;
using ProMatcher.Application.Features.Services.Commands.UpdateService;
using ProMatcher.Application.Features.Services.Queries.GetServiceById;
using ProMatcher.Application.Features.Services.Queries.GetServices;
using ProMatcher.Application.Features.Services.Queries.GetServicesByCategoryId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ServicesController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ServicesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetServiceByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? name = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetServicesQuery(name, pageNumber, pageSize), ct));

    [HttpGet("category/{categoryId:int}")]
    public async Task<IActionResult> GetByCategoryId(int categoryId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetServicesByCategoryIdQuery(categoryId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServiceModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateServiceCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServiceModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateServiceCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteServiceCommand(id), ct));
}
