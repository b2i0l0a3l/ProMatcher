using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocationsByProviderId;

public sealed record GetProviderLocationsByProviderIdQuery(
    Guid ProviderId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetProviderLocationModel>>>;
