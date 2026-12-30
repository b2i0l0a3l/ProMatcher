using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.CustomerProfiles.Commands.CreateCustomerProfile;
using ProMatcher.Application.Features.CustomerProfiles.Commands.DeleteCustomerProfile;
using ProMatcher.Application.Features.CustomerProfiles.Commands.UpdateCustomerProfile;
using ProMatcher.Application.Features.CustomerProfiles.Queries.GetCustomerProfileByUserId;
using ProMatcher.Application.Features.CustomerProfiles.Queries.GetCustomerProfiles;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class CustomerProfilesController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public CustomerProfilesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetCustomerProfileByUserIdQuery(userId), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetCustomerProfilesQuery(pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerProfileModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateCustomerProfileCommand(model), ct));

    [HttpPut("{userId:guid}")]
    public async Task<IActionResult> Update(Guid userId, [FromBody] UpdateCustomerProfileModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateCustomerProfileCommand(userId, model), ct));

    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> Delete(Guid userId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteCustomerProfileCommand(userId), ct));
}
