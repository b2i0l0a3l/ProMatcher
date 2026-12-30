using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequestsByCustomerId;

public sealed class GetServiceRequestsByCustomerIdHandler : IRequestHandler<GetServiceRequestsByCustomerIdQuery, Result<PagedResult<GetServiceRequestModel>>>
{
    private readonly IServiceRequestRepository _serviceRequestRepository;

    public GetServiceRequestsByCustomerIdHandler(IServiceRequestRepository serviceRequestRepository)
    {
        _serviceRequestRepository = serviceRequestRepository;
    }

    public async ValueTask<Result<PagedResult<GetServiceRequestModel>>> Handle(
        GetServiceRequestsByCustomerIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _serviceRequestRepository.GetByCustomerIdAsync(
            request.CustomerId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
