using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Commands.DeleteCustomerProfile;

public sealed class DeleteCustomerProfileHandler : IRequestHandler<DeleteCustomerProfileCommand, Result>
{
    private readonly ICustomerProfileRepository _customerProfileRepository;

    public DeleteCustomerProfileHandler(ICustomerProfileRepository customerProfileRepository)
    {
        _customerProfileRepository = customerProfileRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteCustomerProfileCommand request,
        CancellationToken cancellationToken)
    {
        return await _customerProfileRepository.DeleteAsync(
            request.UserId,
            cancellationToken);
    }
}
