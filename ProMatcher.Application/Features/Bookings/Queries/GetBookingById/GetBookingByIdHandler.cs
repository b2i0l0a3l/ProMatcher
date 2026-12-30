using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Bookings.Queries.GetBookingById;

public sealed class GetBookingByIdHandler : IRequestHandler<GetBookingByIdQuery, Result<GetBookingModel>>
{
    private readonly IBookingRepository _bookingRepository;

    public GetBookingByIdHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async ValueTask<Result<GetBookingModel>> Handle(
        GetBookingByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _bookingRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
