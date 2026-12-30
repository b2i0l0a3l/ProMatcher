using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand(
    Guid Id
) : IRequest<Result>;
