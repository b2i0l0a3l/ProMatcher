using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Commands.DeleteReview;

public sealed class DeleteReviewHandler : IRequestHandler<DeleteReviewCommand, Result>
{
    private readonly IReviewRepository _reviewRepository;

    public DeleteReviewHandler(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteReviewCommand request,
        CancellationToken cancellationToken)
    {
        return await _reviewRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
