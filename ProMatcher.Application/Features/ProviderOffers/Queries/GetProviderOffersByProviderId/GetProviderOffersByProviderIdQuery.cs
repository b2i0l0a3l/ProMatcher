using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffersByProviderId;

public sealed record GetProviderOffersByProviderIdQuery(
    Guid ProviderId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetProviderOfferModel>>>;
