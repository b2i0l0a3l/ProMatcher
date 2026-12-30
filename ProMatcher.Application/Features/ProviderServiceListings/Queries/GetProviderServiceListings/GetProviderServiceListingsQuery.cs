using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListings;

public sealed record GetProviderServiceListingsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetProviderServiceListingModel>>>;
