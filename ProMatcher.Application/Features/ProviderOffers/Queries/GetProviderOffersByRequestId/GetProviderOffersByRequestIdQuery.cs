using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffersByRequestId;

public sealed record GetProviderOffersByRequestIdQuery(
    Guid RequestId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetProviderOfferModel>>>;
