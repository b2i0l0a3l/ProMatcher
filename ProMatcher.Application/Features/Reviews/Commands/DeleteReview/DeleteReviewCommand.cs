using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Commands.DeleteReview;

public sealed record DeleteReviewCommand(
    Guid Id
) : IRequest<Result>;
