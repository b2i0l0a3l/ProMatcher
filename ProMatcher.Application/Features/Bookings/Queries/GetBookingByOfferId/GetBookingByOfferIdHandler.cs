using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Bookings.Queries.GetBookingByOfferId;

public sealed class GetBookingByOfferIdHandler : IRequestHandler<GetBookingByOfferIdQuery, Result<GetBookingModel>>
{
    private readonly IBookingRepository _bookingRepository;

    public GetBookingByOfferIdHandler(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async ValueTask<Result<GetBookingModel>> Handle(
        GetBookingByOfferIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _bookingRepository.GetByOfferIdAsync(
            request.OfferId,
            cancellationToken);
    }
}
