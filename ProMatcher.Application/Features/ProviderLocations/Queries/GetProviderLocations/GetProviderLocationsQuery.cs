using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocations;

public sealed record GetProviderLocationsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetProviderLocationModel>>>;
