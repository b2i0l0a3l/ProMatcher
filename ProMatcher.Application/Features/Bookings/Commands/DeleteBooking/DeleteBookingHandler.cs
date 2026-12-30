using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Bookings.Commands.DeleteBooking;

public sealed class DeleteBookingHandler : IRequestHandler<DeleteBookingCommand, Result>
{
    private readonly IBookingRepository _bookingRepository;

    public DeleteBookingHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteBookingCommand request,
        CancellationToken cancellationToken)
    {
        return await _bookingRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
