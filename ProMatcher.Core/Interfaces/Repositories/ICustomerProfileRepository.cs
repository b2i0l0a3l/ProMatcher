using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface ICustomerProfileRepository
{
    Task<Result<GetCustomerProfileModel>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Result<PagedResult<GetCustomerProfileModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateCustomerProfileModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid userId, UpdateCustomerProfileModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid userId, CancellationToken ct = default);
}
