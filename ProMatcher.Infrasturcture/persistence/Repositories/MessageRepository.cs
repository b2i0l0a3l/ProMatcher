using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<MessageRepository> _logger;

    public MessageRepository(AppDbContext context, ILogger<MessageRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetMessageModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Messages.AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new GetMessageModel(m.Id, m.ConversationId, m.SenderId, m.Content, m.IsRead, m.SentAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(Message), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(Message), id);
            return Errors.Failure(nameof(Message), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetMessageModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Messages.AsNoTracking()
                .OrderByDescending(m => m.SentAt)
                .Select(m => new GetMessageModel(m.Id, m.ConversationId, m.SenderId, m.Content, m.IsRead, m.SentAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(Message));
            return Errors.Failure(nameof(Message), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetMessageModel>>> GetByConversationIdAsync(Guid conversationId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Messages.AsNoTracking()
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.SentAt)
                .Select(m => new GetMessageModel(m.Id, m.ConversationId, m.SenderId, m.Content, m.IsRead, m.SentAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for conversation {ConversationId}", nameof(Message), conversationId);
            return Errors.Failure(nameof(Message), nameof(GetByConversationIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateMessageModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = model.ConversationId,
                SenderId = model.SenderId,
                Content = model.Content,
                IsRead = false,
                SentAt = DateTimeOffset.UtcNow
            };

            await _context.Messages.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(Message));
            return Errors.Failure(nameof(Message), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateMessageModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Messages.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Message), id);

            entity.Content = model.Content;
            entity.IsRead = model.IsRead;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(Message), id);
            return Errors.Failure(nameof(Message), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Messages.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Message), id);
            _context.Messages.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(Message), id);
            return Errors.Failure(nameof(Message), nameof(DeleteAsync));
        }
    }
}
