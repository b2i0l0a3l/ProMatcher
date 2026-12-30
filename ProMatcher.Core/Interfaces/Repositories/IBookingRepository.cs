using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IBookingRepository
{
    Task<Result<GetBookingModel>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<GetBookingModel>> GetByOfferIdAsync(Guid offerId, CancellationToken ct = default);
    Task<Result<PagedResult<GetBookingModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateBookingModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, UpdateBookingModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
