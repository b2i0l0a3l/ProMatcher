using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Queries.GetServiceById;

public sealed class GetServiceByIdHandler : IRequestHandler<GetServiceByIdQuery, Result<GetServiceModel>>
{
    private readonly IServiceRepository _serviceRepository;

    public GetServiceByIdHandler(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async ValueTask<Result<GetServiceModel>> Handle(
        GetServiceByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _serviceRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
