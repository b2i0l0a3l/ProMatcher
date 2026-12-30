using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IAvailabilitySlotRepository
{
    Task<Result<GetAvailabilitySlotModel>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedResult<GetAvailabilitySlotModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PagedResult<GetAvailabilitySlotModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateAvailabilitySlotModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, UpdateAvailabilitySlotModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
