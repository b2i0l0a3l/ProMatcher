using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Queries.GetProviderStatistics;

public sealed class GetProviderStatisticsHandler : IRequestHandler<GetProviderStatisticsQuery, Result<PagedResult<GetProviderStatisticsModel>>>
{
    private readonly IProviderStatisticsRepository _providerStatisticsRepository;

    public GetProviderStatisticsHandler(IProviderStatisticsRepository providerStatisticsRepository)
    {
        _providerStatisticsRepository = providerStatisticsRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderStatisticsModel>>> Handle(
        GetProviderStatisticsQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerStatisticsRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
