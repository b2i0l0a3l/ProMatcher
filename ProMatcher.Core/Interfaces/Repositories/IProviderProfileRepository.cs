using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IProviderProfileRepository
{
    Task<Result<GetProviderProfileModel>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Result<PagedResult<GetProviderProfileModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateProviderProfileModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid userId, UpdateProviderProfileModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid userId, CancellationToken ct = default);
}
