using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOfferById;

public sealed record GetProviderOfferByIdQuery(
    Guid Id
) : IRequest<Result<GetProviderOfferModel>>;
