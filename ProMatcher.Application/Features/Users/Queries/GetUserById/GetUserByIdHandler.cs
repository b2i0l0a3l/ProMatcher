using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Users.Queries.GetUserById;

public sealed class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, Result<GetUserModel>>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async ValueTask<Result<GetUserModel>> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _userRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
