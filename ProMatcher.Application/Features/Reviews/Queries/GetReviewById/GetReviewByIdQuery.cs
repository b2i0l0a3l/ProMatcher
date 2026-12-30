using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviewById;

public sealed record GetReviewByIdQuery(
    Guid Id
) : IRequest<Result<GetReviewModel>>;
