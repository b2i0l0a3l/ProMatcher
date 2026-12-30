using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Commands.UpdateServiceRequest;

public sealed class UpdateServiceRequestHandler : IRequestHandler<UpdateServiceRequestCommand, Result>
{
    private readonly IServiceRequestRepository _serviceRequestRepository;

    public UpdateServiceRequestHandler(IServiceRequestRepository serviceRequestRepository)
    {
        _serviceRequestRepository = serviceRequestRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateServiceRequestCommand request,
        CancellationToken cancellationToken)
    {
        return await _serviceRequestRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
