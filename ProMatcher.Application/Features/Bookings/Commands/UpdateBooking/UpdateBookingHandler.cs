using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Bookings.Commands.UpdateBooking;

public sealed class UpdateBookingHandler : IRequestHandler<UpdateBookingCommand, Result>
{
    private readonly IBookingRepository _bookingRepository;

    public UpdateBookingHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateBookingCommand request,
        CancellationToken cancellationToken)
    {
        return await _bookingRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
