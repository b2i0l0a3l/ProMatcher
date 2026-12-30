using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.Users.Commands.CreateUser;
using ProMatcher.Application.Features.Users.Commands.DeleteUser;
using ProMatcher.Application.Features.Users.Commands.UpdateUser;
using ProMatcher.Application.Features.Users.Queries.GetUserByEmail;
using ProMatcher.Application.Features.Users.Queries.GetUserById;
using ProMatcher.Application.Features.Users.Queries.GetUsers;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class UsersController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetUserByIdQuery(id), ct));

    [HttpGet("by-email/{email}")]
    public async Task<IActionResult> GetByEmail(string email, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetUserByEmailQuery(email), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetUsersQuery(pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateUserCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateUserCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteUserCommand(id), ct));
}
