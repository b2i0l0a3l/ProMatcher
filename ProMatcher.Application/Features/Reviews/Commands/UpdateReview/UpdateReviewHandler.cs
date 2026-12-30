using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Commands.UpdateReview;

public sealed class UpdateReviewHandler : IRequestHandler<UpdateReviewCommand, Result>
{
    private readonly IReviewRepository _reviewRepository;

    public UpdateReviewHandler(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateReviewCommand request,
        CancellationToken cancellationToken)
    {
        return await _reviewRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
