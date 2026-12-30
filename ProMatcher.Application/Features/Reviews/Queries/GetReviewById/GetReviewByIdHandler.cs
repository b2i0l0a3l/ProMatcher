using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviewById;

public sealed class GetReviewByIdHandler : IRequestHandler<GetReviewByIdQuery, Result<GetReviewModel>>
{
    private readonly IReviewRepository _reviewRepository;

    public GetReviewByIdHandler(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async ValueTask<Result<GetReviewModel>> Handle(
        GetReviewByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _reviewRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
