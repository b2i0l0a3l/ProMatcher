using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Queries.GetServices;

public sealed class GetServicesHandler : IRequestHandler<GetServicesQuery, Result<PagedResult<GetServiceModel>>>
{
    private readonly IServiceRepository _serviceRepository;

    public GetServicesHandler(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async ValueTask<Result<PagedResult<GetServiceModel>>> Handle(
        GetServicesQuery request,
        CancellationToken cancellationToken)
    {
        return await _serviceRepository.GetAllAsync(
            request.Name ?? string.Empty,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
