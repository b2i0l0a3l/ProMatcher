using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Bookings.Queries.GetBookings;

public sealed class GetBookingsHandler : IRequestHandler<GetBookingsQuery, Result<PagedResult<GetBookingModel>>>
{
    private readonly IBookingRepository _bookingRepository;

    public GetBookingsHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async ValueTask<Result<PagedResult<GetBookingModel>>> Handle(
        GetBookingsQuery request,
        CancellationToken cancellationToken)
    {
        return await _bookingRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
