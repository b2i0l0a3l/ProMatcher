using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListingById;

public sealed class GetProviderServiceListingByIdHandler : IRequestHandler<GetProviderServiceListingByIdQuery, Result<GetProviderServiceListingModel>>
{
    private readonly IProviderServiceListingRepository _providerServiceListingRepository;

    public GetProviderServiceListingByIdHandler(IProviderServiceListingRepository providerServiceListingRepository)
    {
        _providerServiceListingRepository = providerServiceListingRepository;
    }

    public async ValueTask<Result<GetProviderServiceListingModel>> Handle(
        GetProviderServiceListingByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceListingRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
