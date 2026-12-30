using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Users.Queries.GetUserByEmail;

public sealed class GetUserByEmailHandler : IRequestHandler<GetUserByEmailQuery, Result<GetUserModel>>
{
    private readonly IUserRepository _userRepository;

    public GetUserByEmailHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async ValueTask<Result<GetUserModel>> Handle(
        GetUserByEmailQuery request,
        CancellationToken cancellationToken)
    {
        return await _userRepository.GetByEmailAsync(
            request.Email,
            cancellationToken);
    }
}
