using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Bookings.Queries.GetBookingByOfferId;

public sealed record GetBookingByOfferIdQuery(
    Guid OfferId
) : IRequest<Result<GetBookingModel>>;
