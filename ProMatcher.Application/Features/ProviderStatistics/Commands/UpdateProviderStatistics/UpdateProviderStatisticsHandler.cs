using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Commands.UpdateProviderStatistics;

public sealed class UpdateProviderStatisticsHandler : IRequestHandler<UpdateProviderStatisticsCommand, Result>
{
    private readonly IProviderStatisticsRepository _providerStatisticsRepository;

    public UpdateProviderStatisticsHandler(IProviderStatisticsRepository providerStatisticsRepository)
    {
        _providerStatisticsRepository = providerStatisticsRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateProviderStatisticsCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerStatisticsRepository.UpdateAsync(
            request.ProviderId,
            request.Model,
            cancellationToken);
    }
}
