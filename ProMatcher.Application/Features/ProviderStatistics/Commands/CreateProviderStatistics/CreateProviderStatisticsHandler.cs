using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Commands.CreateProviderStatistics;

public sealed class CreateProviderStatisticsHandler : IRequestHandler<CreateProviderStatisticsCommand, Result<Guid>>
{
    private readonly IProviderStatisticsRepository _providerStatisticsRepository;

    public CreateProviderStatisticsHandler(IProviderStatisticsRepository providerStatisticsRepository)
    {
        _providerStatisticsRepository = providerStatisticsRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateProviderStatisticsCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerStatisticsRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
