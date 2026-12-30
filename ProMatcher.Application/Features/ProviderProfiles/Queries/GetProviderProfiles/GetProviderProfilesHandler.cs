using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderProfiles.Queries.GetProviderProfiles;

public sealed class GetProviderProfilesHandler : IRequestHandler<GetProviderProfilesQuery, Result<PagedResult<GetProviderProfileModel>>>
{
    private readonly IProviderProfileRepository _providerProfileRepository;

    public GetProviderProfilesHandler(IProviderProfileRepository providerProfileRepository)
    {
        _providerProfileRepository = providerProfileRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderProfileModel>>> Handle(
        GetProviderProfilesQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerProfileRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
