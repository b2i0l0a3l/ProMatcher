using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Commands.CreateService;

public sealed class CreateServiceHandler : IRequestHandler<CreateServiceCommand, Result<Guid>>
{
    private readonly IServiceRepository _serviceRepository;

    public CreateServiceHandler(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateServiceCommand request,
        CancellationToken cancellationToken)
    {
        return await _serviceRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
