using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Commands.UpdateProviderOffer;

public sealed record UpdateProviderOfferCommand(
    Guid Id,
    UpdateProviderOfferModel Model
) : IRequest<Result>;
