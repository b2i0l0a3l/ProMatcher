using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ProviderStatisticsRepository : IProviderStatisticsRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProviderStatisticsRepository> _logger;

    public ProviderStatisticsRepository(AppDbContext context, ILogger<ProviderStatisticsRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetProviderStatisticsModel>> GetByProviderIdAsync(Guid providerId, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.ProviderStatistics.AsNoTracking()
                .Where(ps => ps.ProviderId == providerId)
                .Select(ps => new GetProviderStatisticsModel(ps.ProviderId, ps.TotalBookings, ps.CompletedBookings, ps.CancelledBookings, ps.CompletionRate, ps.CancellationRate, ps.TotalReviews, ps.AverageRating, ps.UpdatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(ProviderStatistics), providerId) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} for provider {ProviderId}", nameof(ProviderStatistics), providerId);
            return Errors.Failure(nameof(ProviderStatistics), nameof(GetByProviderIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderStatisticsModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderStatistics.AsNoTracking()
                .OrderByDescending(ps => ps.AverageRating)
                .ThenBy(ps => ps.ProviderId)
                .Select(ps => new GetProviderStatisticsModel(ps.ProviderId, ps.TotalBookings, ps.CompletedBookings, ps.CancelledBookings, ps.CompletionRate, ps.CancellationRate, ps.TotalReviews, ps.AverageRating, ps.UpdatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(ProviderStatistics));
            return Errors.Failure(nameof(ProviderStatistics), nameof(GetAllAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateProviderStatisticsModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new ProviderStatistics
            {
                ProviderId = model.ProviderId,
                TotalBookings = model.TotalBookings,
                CompletedBookings = model.CompletedBookings,
                CancelledBookings = model.CancelledBookings,
                CompletionRate = model.CompletionRate,
                CancellationRate = model.CancellationRate,
                TotalReviews = model.TotalReviews,
                AverageRating = model.AverageRating,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await _context.ProviderStatistics.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.ProviderId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(ProviderStatistics));
            return Errors.Failure(nameof(ProviderStatistics), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid providerId, UpdateProviderStatisticsModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderStatistics.FindAsync([providerId], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderStatistics), providerId);

            entity.TotalBookings = model.TotalBookings;
            entity.CompletedBookings = model.CompletedBookings;
            entity.CancelledBookings = model.CancelledBookings;
            entity.CompletionRate = model.CompletionRate;
            entity.CancellationRate = model.CancellationRate;
            entity.TotalReviews = model.TotalReviews;
            entity.AverageRating = model.AverageRating;
            entity.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} for provider {ProviderId}", nameof(ProviderStatistics), providerId);
            return Errors.Failure(nameof(ProviderStatistics), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid providerId, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderStatistics.FindAsync([providerId], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderStatistics), providerId);
            _context.ProviderStatistics.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} for provider {ProviderId}", nameof(ProviderStatistics), providerId);
            return Errors.Failure(nameof(ProviderStatistics), nameof(DeleteAsync));
        }
    }
}
