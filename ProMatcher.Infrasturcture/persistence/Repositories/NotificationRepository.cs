using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<NotificationRepository> _logger;

    public NotificationRepository(AppDbContext context, ILogger<NotificationRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetNotificationModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Notifications.AsNoTracking()
                .Where(n => n.Id == id)
                .Select(n => new GetNotificationModel(n.Id, n.UserId, n.Title, n.Message, n.Type, n.IsRead, n.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(Notification), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(Notification), id);
            return Errors.Failure(nameof(Notification), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetNotificationModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Notifications.AsNoTracking()
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new GetNotificationModel(n.Id, n.UserId, n.Title, n.Message, n.Type, n.IsRead, n.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(Notification));
            return Errors.Failure(nameof(Notification), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetNotificationModel>>> GetByUserIdAsync(Guid userId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Notifications.AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new GetNotificationModel(n.Id, n.UserId, n.Title, n.Message, n.Type, n.IsRead, n.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for user {UserId}", nameof(Notification), userId);
            return Errors.Failure(nameof(Notification), nameof(GetByUserIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateNotificationModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new Notification
            {
                Id = Guid.NewGuid(),
                UserId = model.UserId,
                Title = model.Title,
                Message = model.Message,
                Type = model.Type,
                IsRead = false,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _context.Notifications.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(Notification));
            return Errors.Failure(nameof(Notification), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateNotificationModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Notifications.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Notification), id);

            entity.IsRead = model.IsRead;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(Notification), id);
            return Errors.Failure(nameof(Notification), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Notifications.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Notification), id);
            _context.Notifications.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(Notification), id);
            return Errors.Failure(nameof(Notification), nameof(DeleteAsync));
        }
    }
}
