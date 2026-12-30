using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Commands.UpdateService;

public sealed class UpdateServiceHandler : IRequestHandler<UpdateServiceCommand, Result>
{
    private readonly IServiceRepository _serviceRepository;

    public UpdateServiceHandler(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateServiceCommand request,
        CancellationToken cancellationToken)
    {
        return await _serviceRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
