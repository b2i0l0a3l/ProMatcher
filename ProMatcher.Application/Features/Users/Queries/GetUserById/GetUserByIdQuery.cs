using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery(
    Guid Id
) : IRequest<Result<GetUserModel>>;
