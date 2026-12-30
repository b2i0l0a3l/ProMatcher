using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ConversationRepository> _logger;

    public ConversationRepository(AppDbContext context, ILogger<ConversationRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetConversationModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Conversations.AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new GetConversationModel(c.Id, c.RequestId, c.CustomerId, c.ProviderId, c.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(Conversation), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(Conversation), id);
            return Errors.Failure(nameof(Conversation), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetConversationModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Conversations.AsNoTracking()
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new GetConversationModel(c.Id, c.RequestId, c.CustomerId, c.ProviderId, c.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(Conversation));
            return Errors.Failure(nameof(Conversation), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetConversationModel>>> GetByRequestIdAsync(Guid requestId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Conversations.AsNoTracking()
                .Where(c => c.RequestId == requestId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new GetConversationModel(c.Id, c.RequestId, c.CustomerId, c.ProviderId, c.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for request {RequestId}", nameof(Conversation), requestId);
            return Errors.Failure(nameof(Conversation), nameof(GetByRequestIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateConversationModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new Conversation
            {
                Id = Guid.NewGuid(),
                RequestId = model.RequestId,
                CustomerId = model.CustomerId,
                ProviderId = model.ProviderId,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _context.Conversations.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(Conversation));
            return Errors.Failure(nameof(Conversation), nameof(AddAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Conversations.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Conversation), id);
            _context.Conversations.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(Conversation), id);
            return Errors.Failure(nameof(Conversation), nameof(DeleteAsync));
        }
    }
}
