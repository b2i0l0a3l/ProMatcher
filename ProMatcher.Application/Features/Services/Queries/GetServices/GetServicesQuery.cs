using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Queries.GetServices;

public sealed record GetServicesQuery(
    string? Name = null,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetServiceModel>>>;
