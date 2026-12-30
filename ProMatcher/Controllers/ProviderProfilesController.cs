using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.ProviderProfiles.Commands.CreateProviderProfile;
using ProMatcher.Application.Features.ProviderProfiles.Commands.DeleteProviderProfile;
using ProMatcher.Application.Features.ProviderProfiles.Commands.UpdateProviderProfile;
using ProMatcher.Application.Features.ProviderProfiles.Queries.GetProviderProfileByUserId;
using ProMatcher.Application.Features.ProviderProfiles.Queries.GetProviderProfiles;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ProviderProfilesController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ProviderProfilesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetProviderProfileByUserIdQuery(userId), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetProviderProfilesQuery(pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProviderProfileModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateProviderProfileCommand(model), ct));

    [HttpPut("{userId:guid}")]
    public async Task<IActionResult> Update(Guid userId, [FromBody] UpdateProviderProfileModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateProviderProfileCommand(userId, model), ct));

    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> Delete(Guid userId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteProviderProfileCommand(userId), ct));
}
