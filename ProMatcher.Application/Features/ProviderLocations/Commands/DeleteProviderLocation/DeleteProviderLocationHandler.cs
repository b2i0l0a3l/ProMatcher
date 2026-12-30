using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Commands.DeleteProviderLocation;

public sealed class DeleteProviderLocationHandler : IRequestHandler<DeleteProviderLocationCommand, Result>
{
    private readonly IProviderLocationRepository _providerLocationRepository;

    public DeleteProviderLocationHandler(IProviderLocationRepository providerLocationRepository)
    {
        _providerLocationRepository = providerLocationRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteProviderLocationCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerLocationRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
