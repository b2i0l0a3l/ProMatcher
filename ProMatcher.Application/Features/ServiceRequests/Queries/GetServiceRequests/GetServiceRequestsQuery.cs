using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequests;

public sealed record GetServiceRequestsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetServiceRequestModel>>>;
