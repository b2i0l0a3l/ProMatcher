using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IProviderServiceListingRepository
{
    Task<Result<GetProviderServiceListingModel>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedResult<GetProviderServiceListingModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PagedResult<GetProviderServiceListingModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateProviderServiceListingModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, UpdateProviderServiceListingModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
