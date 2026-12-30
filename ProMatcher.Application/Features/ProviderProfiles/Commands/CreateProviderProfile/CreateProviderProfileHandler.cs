using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderProfiles.Commands.CreateProviderProfile;

public sealed class CreateProviderProfileHandler : IRequestHandler<CreateProviderProfileCommand, Result<Guid>>
{
    private readonly IProviderProfileRepository _providerProfileRepository;

    public CreateProviderProfileHandler(IProviderProfileRepository providerProfileRepository)
    {
        _providerProfileRepository = providerProfileRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateProviderProfileCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerProfileRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
