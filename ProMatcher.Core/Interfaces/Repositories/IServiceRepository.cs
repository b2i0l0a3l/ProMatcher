using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IServiceRepository
{
    Task<Result<GetServiceModel>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedResult<GetServiceModel>>> GetAllAsync(string name ,int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PagedResult<GetServiceModel>>> GetByCategoryIdAsync(int categoryId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateServiceModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, UpdateServiceModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
