using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Commands.DeleteProviderOffer;

public sealed record DeleteProviderOfferCommand(
    Guid Id
) : IRequest<Result>;
