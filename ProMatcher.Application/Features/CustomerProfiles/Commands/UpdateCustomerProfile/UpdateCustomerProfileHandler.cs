using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Commands.UpdateCustomerProfile;

public sealed class UpdateCustomerProfileHandler : IRequestHandler<UpdateCustomerProfileCommand, Result>
{
    private readonly ICustomerProfileRepository _customerProfileRepository;

    public UpdateCustomerProfileHandler(ICustomerProfileRepository customerProfileRepository)
    {
        _customerProfileRepository = customerProfileRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateCustomerProfileCommand request,
        CancellationToken cancellationToken)
    {
        return await _customerProfileRepository.UpdateAsync(
            request.UserId,
            request.Model,
            cancellationToken);
    }
}
