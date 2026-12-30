using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequestById;

public sealed record GetServiceRequestByIdQuery(
    Guid Id
) : IRequest<Result<GetServiceRequestModel>>;
