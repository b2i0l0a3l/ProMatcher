using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Queries.GetCustomerProfiles;

public sealed class GetCustomerProfilesHandler : IRequestHandler<GetCustomerProfilesQuery, Result<PagedResult<GetCustomerProfileModel>>>
{
    private readonly ICustomerProfileRepository _customerProfileRepository;

    public GetCustomerProfilesHandler(ICustomerProfileRepository customerProfileRepository)
    {
        _customerProfileRepository = customerProfileRepository;
    }

    public async ValueTask<Result<PagedResult<GetCustomerProfileModel>>> Handle(
        GetCustomerProfilesQuery request,
        CancellationToken cancellationToken)
    {
        return await _customerProfileRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
