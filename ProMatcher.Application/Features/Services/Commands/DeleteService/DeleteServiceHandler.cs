using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Commands.DeleteService;

public sealed class DeleteServiceHandler : IRequestHandler<DeleteServiceCommand, Result>
{
    private readonly IServiceRepository _serviceRepository;

    public DeleteServiceHandler(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteServiceCommand request,
        CancellationToken cancellationToken)
    {
        return await _serviceRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
