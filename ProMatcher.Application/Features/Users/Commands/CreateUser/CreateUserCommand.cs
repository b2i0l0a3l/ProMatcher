using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Users.Commands.CreateUser;

public sealed record CreateUserCommand(
    CreateUserModel Model
) : IRequest<Result<Guid>>;
