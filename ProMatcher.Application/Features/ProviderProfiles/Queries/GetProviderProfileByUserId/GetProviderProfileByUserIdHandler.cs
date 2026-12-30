using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderProfiles.Queries.GetProviderProfileByUserId;

public sealed class GetProviderProfileByUserIdHandler : IRequestHandler<GetProviderProfileByUserIdQuery, Result<GetProviderProfileModel>>
{
    private readonly IProviderProfileRepository _providerProfileRepository;

    public GetProviderProfileByUserIdHandler(IProviderProfileRepository providerProfileRepository)
    {
        _providerProfileRepository = providerProfileRepository;
    }

    public async ValueTask<Result<GetProviderProfileModel>> Handle(
        GetProviderProfileByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerProfileRepository.GetByUserIdAsync(
            request.UserId,
            cancellationToken);
    }
}
