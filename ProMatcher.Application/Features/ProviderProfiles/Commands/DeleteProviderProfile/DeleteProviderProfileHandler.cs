using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderProfiles.Commands.DeleteProviderProfile;

public sealed class DeleteProviderProfileHandler : IRequestHandler<DeleteProviderProfileCommand, Result>
{
    private readonly IProviderProfileRepository _providerProfileRepository;

    public DeleteProviderProfileHandler(IProviderProfileRepository providerProfileRepository)
    {
        _providerProfileRepository = providerProfileRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteProviderProfileCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerProfileRepository.DeleteAsync(
            request.UserId,
            cancellationToken);
    }
}
