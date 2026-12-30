using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Commands.CreateReview;

public sealed class CreateReviewHandler : IRequestHandler<CreateReviewCommand, Result<Guid>>
{
    private readonly IReviewRepository _reviewRepository;

    public CreateReviewHandler(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateReviewCommand request,
        CancellationToken cancellationToken)
    {
        return await _reviewRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
