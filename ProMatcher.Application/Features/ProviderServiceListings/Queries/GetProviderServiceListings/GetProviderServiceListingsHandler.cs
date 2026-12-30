using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListings;

public sealed class GetProviderServiceListingsHandler : IRequestHandler<GetProviderServiceListingsQuery, Result<PagedResult<GetProviderServiceListingModel>>>
{
    private readonly IProviderServiceListingRepository _providerServiceListingRepository;

    public GetProviderServiceListingsHandler(IProviderServiceListingRepository providerServiceListingRepository)
    {
        _providerServiceListingRepository = providerServiceListingRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderServiceListingModel>>> Handle(
        GetProviderServiceListingsQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceListingRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
