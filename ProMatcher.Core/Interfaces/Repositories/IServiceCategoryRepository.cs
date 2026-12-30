using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IServiceCategoryRepository
{
    Task<Result<GetServiceCategoryModel>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<PagedResult<GetServiceCategoryModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<int>> AddAsync(CreateServiceCategoryModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(int id, UpdateServiceCategoryModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
