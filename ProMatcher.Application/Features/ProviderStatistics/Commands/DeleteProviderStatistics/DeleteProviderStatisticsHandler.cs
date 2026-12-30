using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Commands.DeleteProviderStatistics;

public sealed class DeleteProviderStatisticsHandler : IRequestHandler<DeleteProviderStatisticsCommand, Result>
{
    private readonly IProviderStatisticsRepository _providerStatisticsRepository;

    public DeleteProviderStatisticsHandler(IProviderStatisticsRepository providerStatisticsRepository)
    {
        _providerStatisticsRepository = providerStatisticsRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteProviderStatisticsCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerStatisticsRepository.DeleteAsync(
            request.ProviderId,
            cancellationToken);
    }
}
