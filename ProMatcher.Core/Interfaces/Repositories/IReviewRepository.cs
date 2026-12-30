using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IReviewRepository
{
    Task<Result<GetReviewModel>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<GetReviewModel>> GetByBookingIdAsync(Guid bookingId, CancellationToken ct = default);
    Task<Result<PagedResult<GetReviewModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PagedResult<GetReviewModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateReviewModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, UpdateReviewModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
