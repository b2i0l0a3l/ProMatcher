using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Users.Queries.GetUserByEmail;

public sealed record GetUserByEmailQuery(
    string Email
) : IRequest<Result<GetUserModel>>;
