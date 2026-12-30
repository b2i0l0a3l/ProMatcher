using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServiceById;

public sealed class GetProviderServiceByIdHandler : IRequestHandler<GetProviderServiceByIdQuery, Result<GetProviderServiceModel>>
{
    private readonly IProviderServiceRepository _providerServiceRepository;

    public GetProviderServiceByIdHandler(IProviderServiceRepository providerServiceRepository)
    {
        _providerServiceRepository = providerServiceRepository;
    }

    public async ValueTask<Result<GetProviderServiceModel>> Handle(
        GetProviderServiceByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceRepository.GetByIdAsync(
            request.ProviderId,
            request.ServiceId,
            cancellationToken);
    }
}
