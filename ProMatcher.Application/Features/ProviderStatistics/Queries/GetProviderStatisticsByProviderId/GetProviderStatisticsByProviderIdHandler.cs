using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Queries.GetProviderStatisticsByProviderId;

public sealed class GetProviderStatisticsByProviderIdHandler : IRequestHandler<GetProviderStatisticsByProviderIdQuery, Result<GetProviderStatisticsModel>>
{
    private readonly IProviderStatisticsRepository _providerStatisticsRepository;

    public GetProviderStatisticsByProviderIdHandler(IProviderStatisticsRepository providerStatisticsRepository)
    {
        _providerStatisticsRepository = providerStatisticsRepository;
    }

    public async ValueTask<Result<GetProviderStatisticsModel>> Handle(
        GetProviderStatisticsByProviderIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerStatisticsRepository.GetByProviderIdAsync(
            request.ProviderId,
            cancellationToken);
    }
}
