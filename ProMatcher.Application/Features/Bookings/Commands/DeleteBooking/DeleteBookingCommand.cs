using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Bookings.Commands.DeleteBooking;

public sealed record DeleteBookingCommand(
    Guid Id
) : IRequest<Result>;
