using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequests;

public sealed class GetServiceRequestsHandler : IRequestHandler<GetServiceRequestsQuery, Result<PagedResult<GetServiceRequestModel>>>
{
    private readonly IServiceRequestRepository _serviceRequestRepository;

    public GetServiceRequestsHandler(IServiceRequestRepository serviceRequestRepository)
    {
        _serviceRequestRepository = serviceRequestRepository;
    }

    public async ValueTask<Result<PagedResult<GetServiceRequestModel>>> Handle(
        GetServiceRequestsQuery request,
        CancellationToken cancellationToken)
    {
        return await _serviceRequestRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
