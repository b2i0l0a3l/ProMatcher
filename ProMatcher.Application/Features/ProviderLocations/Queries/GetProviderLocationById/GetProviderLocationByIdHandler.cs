using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocationById;

public sealed class GetProviderLocationByIdHandler : IRequestHandler<GetProviderLocationByIdQuery, Result<GetProviderLocationModel>>
{
    private readonly IProviderLocationRepository _providerLocationRepository;

    public GetProviderLocationByIdHandler(IProviderLocationRepository providerLocationRepository)
    {
        _providerLocationRepository = providerLocationRepository;
    }

    public async ValueTask<Result<GetProviderLocationModel>> Handle(
        GetProviderLocationByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerLocationRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
