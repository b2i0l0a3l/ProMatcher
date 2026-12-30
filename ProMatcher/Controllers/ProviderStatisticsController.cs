using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.ProviderStatistics.Commands.CreateProviderStatistics;
using ProMatcher.Application.Features.ProviderStatistics.Commands.DeleteProviderStatistics;
using ProMatcher.Application.Features.ProviderStatistics.Commands.UpdateProviderStatistics;
using ProMatcher.Application.Features.ProviderStatistics.Queries.GetProviderStatistics;
using ProMatcher.Application.Features.ProviderStatistics.Queries.GetProviderStatisticsByProviderId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ProviderStatisticsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ProviderStatisticsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{providerId:guid}")]
    public async Task<IActionResult> GetByProviderId(Guid providerId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetProviderStatisticsByProviderIdQuery(providerId), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderStatisticsQuery(pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProviderStatisticsModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateProviderStatisticsCommand(model), ct));

    [HttpPut("{providerId:guid}")]
    public async Task<IActionResult> Update(Guid providerId, [FromBody] UpdateProviderStatisticsModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateProviderStatisticsCommand(providerId, model), ct));

    [HttpDelete("{providerId:guid}")]
    public async Task<IActionResult> Delete(Guid providerId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteProviderStatisticsCommand(providerId), ct));
}
