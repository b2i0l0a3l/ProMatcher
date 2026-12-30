using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServices;

public sealed class GetProviderServicesHandler : IRequestHandler<GetProviderServicesQuery, Result<PagedResult<GetProviderServiceModel>>>
{
    private readonly IProviderServiceRepository _providerServiceRepository;

    public GetProviderServicesHandler(IProviderServiceRepository providerServiceRepository)
    {
        _providerServiceRepository = providerServiceRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderServiceModel>>> Handle(
        GetProviderServicesQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
