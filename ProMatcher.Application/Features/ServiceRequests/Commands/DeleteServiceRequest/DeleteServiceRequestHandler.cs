using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Commands.DeleteServiceRequest;

public sealed class DeleteServiceRequestHandler : IRequestHandler<DeleteServiceRequestCommand, Result>
{
    private readonly IServiceRequestRepository _serviceRequestRepository;

    public DeleteServiceRequestHandler(IServiceRequestRepository serviceRequestRepository)
    {
        _serviceRequestRepository = serviceRequestRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteServiceRequestCommand request,
        CancellationToken cancellationToken)
    {
        return await _serviceRequestRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
