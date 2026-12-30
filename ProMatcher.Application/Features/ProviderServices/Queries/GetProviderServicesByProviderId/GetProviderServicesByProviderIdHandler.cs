using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServicesByProviderId;

public sealed class GetProviderServicesByProviderIdHandler : IRequestHandler<GetProviderServicesByProviderIdQuery, Result<PagedResult<GetProviderServiceModel>>>
{
    private readonly IProviderServiceRepository _providerServiceRepository;

    public GetProviderServicesByProviderIdHandler(IProviderServiceRepository providerServiceRepository)
    {
        _providerServiceRepository = providerServiceRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderServiceModel>>> Handle(
        GetProviderServicesByProviderIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceRepository.GetByProviderIdAsync(
            request.ProviderId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
