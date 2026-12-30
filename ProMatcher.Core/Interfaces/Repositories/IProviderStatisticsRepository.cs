using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IProviderStatisticsRepository
{
    Task<Result<GetProviderStatisticsModel>> GetByProviderIdAsync(Guid providerId, CancellationToken ct = default);
    Task<Result<PagedResult<GetProviderStatisticsModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateProviderStatisticsModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid providerId, UpdateProviderStatisticsModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid providerId, CancellationToken ct = default);
}
