using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Commands.UpdateProviderLocation;

public sealed class UpdateProviderLocationHandler : IRequestHandler<UpdateProviderLocationCommand, Result>
{
    private readonly IProviderLocationRepository _providerLocationRepository;

    public UpdateProviderLocationHandler(IProviderLocationRepository providerLocationRepository)
    {
        _providerLocationRepository = providerLocationRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateProviderLocationCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerLocationRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
