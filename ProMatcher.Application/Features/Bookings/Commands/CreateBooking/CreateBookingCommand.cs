using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Bookings.Commands.CreateBooking;

public sealed record CreateBookingCommand(
    CreateBookingModel Model
) : IRequest<Result<Guid>>;
