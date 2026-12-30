using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocations;

public sealed class GetProviderLocationsHandler : IRequestHandler<GetProviderLocationsQuery, Result<PagedResult<GetProviderLocationModel>>>
{
    private readonly IProviderLocationRepository _providerLocationRepository;

    public GetProviderLocationsHandler(IProviderLocationRepository providerLocationRepository)
    {
        _providerLocationRepository = providerLocationRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderLocationModel>>> Handle(
        GetProviderLocationsQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerLocationRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
