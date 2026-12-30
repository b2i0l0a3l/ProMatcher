using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Bookings.Queries.GetBookingById;

public sealed record GetBookingByIdQuery(
    Guid Id
) : IRequest<Result<GetBookingModel>>;
