using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface INotificationRepository
{
    Task<Result<GetNotificationModel>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedResult<GetNotificationModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PagedResult<GetNotificationModel>>> GetByUserIdAsync(Guid userId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateNotificationModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, UpdateNotificationModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
