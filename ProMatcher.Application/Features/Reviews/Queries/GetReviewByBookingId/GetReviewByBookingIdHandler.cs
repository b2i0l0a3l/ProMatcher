using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviewByBookingId;

public sealed class GetReviewByBookingIdHandler : IRequestHandler<GetReviewByBookingIdQuery, Result<GetReviewModel>>
{
    private readonly IReviewRepository _reviewRepository;

    public GetReviewByBookingIdHandler(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async ValueTask<Result<GetReviewModel>> Handle(
        GetReviewByBookingIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _reviewRepository.GetByBookingIdAsync(
            request.BookingId,
            cancellationToken);
    }
}
