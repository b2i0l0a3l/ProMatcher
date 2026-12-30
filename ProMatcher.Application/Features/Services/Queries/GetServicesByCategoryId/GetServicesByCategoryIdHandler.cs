using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Queries.GetServicesByCategoryId;

public sealed class GetServicesByCategoryIdHandler : IRequestHandler<GetServicesByCategoryIdQuery, Result<PagedResult<GetServiceModel>>>
{
    private readonly IServiceRepository _serviceRepository;

    public GetServicesByCategoryIdHandler(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async ValueTask<Result<PagedResult<GetServiceModel>>> Handle(
        GetServicesByCategoryIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _serviceRepository.GetByCategoryIdAsync(
            request.CategoryId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
