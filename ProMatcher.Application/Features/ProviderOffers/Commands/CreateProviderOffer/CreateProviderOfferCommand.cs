using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Commands.CreateProviderOffer;

public sealed record CreateProviderOfferCommand(
    CreateProviderOfferModel Model
) : IRequest<Result<Guid>>;
