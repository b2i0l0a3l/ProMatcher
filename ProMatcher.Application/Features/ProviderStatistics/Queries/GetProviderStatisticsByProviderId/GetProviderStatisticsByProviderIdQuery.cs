using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Queries.GetProviderStatisticsByProviderId;

public sealed record GetProviderStatisticsByProviderIdQuery(
    Guid ProviderId
) : IRequest<Result<GetProviderStatisticsModel>>;
