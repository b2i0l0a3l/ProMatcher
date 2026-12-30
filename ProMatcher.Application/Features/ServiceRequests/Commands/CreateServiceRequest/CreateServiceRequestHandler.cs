using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Commands.CreateServiceRequest;

public sealed class CreateServiceRequestHandler : IRequestHandler<CreateServiceRequestCommand, Result<Guid>>
{
    private readonly IServiceRequestRepository _serviceRequestRepository;

    public CreateServiceRequestHandler(IServiceRequestRepository serviceRequestRepository)
    {
        _serviceRequestRepository = serviceRequestRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateServiceRequestCommand request,
        CancellationToken cancellationToken)
    {
        return await _serviceRequestRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
