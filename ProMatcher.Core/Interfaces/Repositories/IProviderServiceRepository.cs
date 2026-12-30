using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IProviderServiceRepository
{
    Task<Result<GetProviderServiceModel>> GetByIdAsync(Guid providerId, Guid serviceId, CancellationToken ct = default);
    Task<Result<PagedResult<GetProviderServiceModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PagedResult<GetProviderServiceModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<(Guid ProviderId, Guid ServiceId)>> AddAsync(CreateProviderServiceModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid providerId, Guid serviceId, UpdateProviderServiceModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid providerId, Guid serviceId, CancellationToken ct = default);
}
