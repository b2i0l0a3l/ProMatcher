using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Queries.GetCustomerProfileByUserId;

public sealed class GetCustomerProfileByUserIdHandler : IRequestHandler<GetCustomerProfileByUserIdQuery, Result<GetCustomerProfileModel>>
{
    private readonly ICustomerProfileRepository _customerProfileRepository;

    public GetCustomerProfileByUserIdHandler(ICustomerProfileRepository customerProfileRepository)
    {
        _customerProfileRepository = customerProfileRepository;
    }

    public async ValueTask<Result<GetCustomerProfileModel>> Handle(
        GetCustomerProfileByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _customerProfileRepository.GetByUserIdAsync(
            request.UserId,
            cancellationToken);
    }
}
