using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<Result<GetUserModel>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<GetUserModel>> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Result<PagedResult<GetUserModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateUserModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, UpdateUserModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
