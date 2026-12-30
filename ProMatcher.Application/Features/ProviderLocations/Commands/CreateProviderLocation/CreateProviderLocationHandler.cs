using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Commands.CreateProviderLocation;

public sealed class CreateProviderLocationHandler : IRequestHandler<CreateProviderLocationCommand, Result<Guid>>
{
    private readonly IProviderLocationRepository _providerLocationRepository;

    public CreateProviderLocationHandler(IProviderLocationRepository providerLocationRepository)
    {
        _providerLocationRepository = providerLocationRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateProviderLocationCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerLocationRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
