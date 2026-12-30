using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderProfiles.Commands.UpdateProviderProfile;

public sealed class UpdateProviderProfileHandler : IRequestHandler<UpdateProviderProfileCommand, Result>
{
    private readonly IProviderProfileRepository _providerProfileRepository;

    public UpdateProviderProfileHandler(IProviderProfileRepository providerProfileRepository)
    {
        _providerProfileRepository = providerProfileRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateProviderProfileCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerProfileRepository.UpdateAsync(
            request.UserId,
            request.Model,
            cancellationToken);
    }
}
