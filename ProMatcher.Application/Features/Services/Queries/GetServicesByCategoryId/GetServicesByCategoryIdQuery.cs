using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Queries.GetServicesByCategoryId;

public sealed record GetServicesByCategoryIdQuery(
    int CategoryId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetServiceModel>>>;
