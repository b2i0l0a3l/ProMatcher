using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Queries.GetCustomerProfiles;

public sealed record GetCustomerProfilesQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetCustomerProfileModel>>>;
