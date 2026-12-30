using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequestById;

public sealed class GetServiceRequestByIdHandler : IRequestHandler<GetServiceRequestByIdQuery, Result<GetServiceRequestModel>>
{
    private readonly IServiceRequestRepository _serviceRequestRepository;

    public GetServiceRequestByIdHandler(IServiceRequestRepository serviceRequestRepository)
    {
        _serviceRequestRepository = serviceRequestRepository;
    }

    public async ValueTask<Result<GetServiceRequestModel>> Handle(
        GetServiceRequestByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _serviceRequestRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
