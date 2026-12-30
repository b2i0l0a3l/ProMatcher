using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequestsByCustomerId;

public sealed record GetServiceRequestsByCustomerIdQuery(
    Guid CustomerId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetServiceRequestModel>>>;
