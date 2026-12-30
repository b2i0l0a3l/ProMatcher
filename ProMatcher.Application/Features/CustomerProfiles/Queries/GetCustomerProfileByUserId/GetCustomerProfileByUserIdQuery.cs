using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Queries.GetCustomerProfileByUserId;

public sealed record GetCustomerProfileByUserIdQuery(
    Guid UserId
) : IRequest<Result<GetCustomerProfileModel>>;
