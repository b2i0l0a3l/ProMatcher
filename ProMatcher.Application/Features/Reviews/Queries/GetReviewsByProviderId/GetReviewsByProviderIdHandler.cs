using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviewsByProviderId;

public sealed class GetReviewsByProviderIdHandler : IRequestHandler<GetReviewsByProviderIdQuery, Result<PagedResult<GetReviewModel>>>
{
    private readonly IReviewRepository _reviewRepository;

    public GetReviewsByProviderIdHandler(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async ValueTask<Result<PagedResult<GetReviewModel>>> Handle(
        GetReviewsByProviderIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _reviewRepository.GetByProviderIdAsync(
            request.ProviderId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
