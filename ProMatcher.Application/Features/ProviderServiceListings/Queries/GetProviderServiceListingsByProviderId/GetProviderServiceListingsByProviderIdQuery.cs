using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListingsByProviderId;

public sealed record GetProviderServiceListingsByProviderIdQuery(
    Guid ProviderId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetProviderServiceListingModel>>>;
