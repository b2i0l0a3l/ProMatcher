using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListingsByProviderId;

public sealed class GetProviderServiceListingsByProviderIdHandler : IRequestHandler<GetProviderServiceListingsByProviderIdQuery, Result<PagedResult<GetProviderServiceListingModel>>>
{
    private readonly IProviderServiceListingRepository _providerServiceListingRepository;

    public GetProviderServiceListingsByProviderIdHandler(IProviderServiceListingRepository providerServiceListingRepository)
    {
        _providerServiceListingRepository = providerServiceListingRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderServiceListingModel>>> Handle(
        GetProviderServiceListingsByProviderIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceListingRepository.GetByProviderIdAsync(
            request.ProviderId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
