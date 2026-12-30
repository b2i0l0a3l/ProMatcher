using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class AvailabilitySlotRepository : IAvailabilitySlotRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<AvailabilitySlotRepository> _logger;

    public AvailabilitySlotRepository(AppDbContext context, ILogger<AvailabilitySlotRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetAvailabilitySlotModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.AvailabilitySlots.AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new GetAvailabilitySlotModel(a.Id, a.ProviderId, a.StartAt, a.EndAt, a.IsAvailable))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(AvailabilitySlot), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(AvailabilitySlot), id);
            return Errors.Failure(nameof(AvailabilitySlot), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetAvailabilitySlotModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.AvailabilitySlots.AsNoTracking()
                .OrderBy(a => a.StartAt)
                .Select(a => new GetAvailabilitySlotModel(a.Id, a.ProviderId, a.StartAt, a.EndAt, a.IsAvailable))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(AvailabilitySlot));
            return Errors.Failure(nameof(AvailabilitySlot), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetAvailabilitySlotModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.AvailabilitySlots.AsNoTracking()
                .Where(a => a.ProviderId == providerId)
                .OrderBy(a => a.StartAt)
                .Select(a => new GetAvailabilitySlotModel(a.Id, a.ProviderId, a.StartAt, a.EndAt, a.IsAvailable))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for provider {ProviderId}", nameof(AvailabilitySlot), providerId);
            return Errors.Failure(nameof(AvailabilitySlot), nameof(GetByProviderIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateAvailabilitySlotModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new AvailabilitySlot
            {
                Id = Guid.NewGuid(),
                ProviderId = model.ProviderId,
                StartAt = model.StartAt,
                EndAt = model.EndAt,
                IsAvailable = model.IsAvailable
            };

            await _context.AvailabilitySlots.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(AvailabilitySlot));
            return Errors.Failure(nameof(AvailabilitySlot), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateAvailabilitySlotModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.AvailabilitySlots.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(AvailabilitySlot), id);

            entity.StartAt = model.StartAt;
            entity.EndAt = model.EndAt;
            entity.IsAvailable = model.IsAvailable;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(AvailabilitySlot), id);
            return Errors.Failure(nameof(AvailabilitySlot), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.AvailabilitySlots.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(AvailabilitySlot), id);
            _context.AvailabilitySlots.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(AvailabilitySlot), id);
            return Errors.Failure(nameof(AvailabilitySlot), nameof(DeleteAsync));
        }
    }
}
