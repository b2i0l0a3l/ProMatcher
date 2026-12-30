using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IConversationRepository
{
    Task<Result<GetConversationModel>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedResult<GetConversationModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PagedResult<GetConversationModel>>> GetByRequestIdAsync(Guid requestId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateConversationModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
