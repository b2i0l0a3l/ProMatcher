using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocationsByProviderId;

public sealed class GetProviderLocationsByProviderIdHandler : IRequestHandler<GetProviderLocationsByProviderIdQuery, Result<PagedResult<GetProviderLocationModel>>>
{
    private readonly IProviderLocationRepository _providerLocationRepository;

    public GetProviderLocationsByProviderIdHandler(IProviderLocationRepository providerLocationRepository)
    {
        _providerLocationRepository = providerLocationRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderLocationModel>>> Handle(
        GetProviderLocationsByProviderIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerLocationRepository.GetByProviderIdAsync(
            request.ProviderId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
