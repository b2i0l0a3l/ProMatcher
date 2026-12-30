using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Commands.CreateReview;

public sealed record CreateReviewCommand(
    CreateReviewModel Model
) : IRequest<Result<Guid>>;
