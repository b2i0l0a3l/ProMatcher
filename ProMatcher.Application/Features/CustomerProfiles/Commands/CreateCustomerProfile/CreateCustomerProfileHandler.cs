using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Commands.CreateCustomerProfile;

public sealed class CreateCustomerProfileHandler : IRequestHandler<CreateCustomerProfileCommand, Result<Guid>>
{
    private readonly ICustomerProfileRepository _customerProfileRepository;

    public CreateCustomerProfileHandler(ICustomerProfileRepository customerProfileRepository)
    {
        _customerProfileRepository = customerProfileRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateCustomerProfileCommand request,
        CancellationToken cancellationToken)
    {
        return await _customerProfileRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
