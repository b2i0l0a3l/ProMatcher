using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviewsByProviderId;

public sealed record GetReviewsByProviderIdQuery(
    Guid ProviderId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetReviewModel>>>;
