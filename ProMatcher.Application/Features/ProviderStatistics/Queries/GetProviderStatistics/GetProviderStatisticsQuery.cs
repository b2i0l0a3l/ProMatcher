using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Queries.GetProviderStatistics;

public sealed record GetProviderStatisticsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetProviderStatisticsModel>>>;
