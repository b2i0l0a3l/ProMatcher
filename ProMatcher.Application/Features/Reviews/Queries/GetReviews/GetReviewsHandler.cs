using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviews;

public sealed class GetReviewsHandler : IRequestHandler<GetReviewsQuery, Result<PagedResult<GetReviewModel>>>
{
    private readonly IReviewRepository _reviewRepository;

    public GetReviewsHandler(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async ValueTask<Result<PagedResult<GetReviewModel>>> Handle(
        GetReviewsQuery request,
        CancellationToken cancellationToken)
    {
        return await _reviewRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
