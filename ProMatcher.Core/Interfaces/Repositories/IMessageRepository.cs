using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Core.Interfaces.Repositories;

public interface IMessageRepository
{
    Task<Result<GetMessageModel>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedResult<GetMessageModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PagedResult<GetMessageModel>>> GetByConversationIdAsync(Guid conversationId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<Guid>> AddAsync(CreateMessageModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(Guid id, UpdateMessageModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
