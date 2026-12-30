using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ProviderProfileRepository : IProviderProfileRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProviderProfileRepository> _logger;

    public ProviderProfileRepository(AppDbContext context, ILogger<ProviderProfileRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetProviderProfileModel>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.ProviderProfiles.AsNoTracking()
                .Where(pp => pp.UserId == userId)
                .Select(pp => new GetProviderProfileModel(pp.UserId, pp.Bio, pp.YearsOfExperience, pp.IsVerified, pp.AverageRating, pp.CompletedJobs))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(ProviderProfile), userId) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} for user {UserId}", nameof(ProviderProfile), userId);
            return Errors.Failure(nameof(ProviderProfile), nameof(GetByUserIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderProfileModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderProfiles.AsNoTracking()
                .OrderByDescending(pp => pp.AverageRating)
                .ThenBy(pp => pp.UserId)
                .Select(pp => new GetProviderProfileModel(pp.UserId, pp.Bio, pp.YearsOfExperience, pp.IsVerified, pp.AverageRating, pp.CompletedJobs))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(ProviderProfile));
            return Errors.Failure(nameof(ProviderProfile), nameof(GetAllAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateProviderProfileModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new ProviderProfile
            {
                UserId = model.UserId,
                Bio = model.Bio,
                YearsOfExperience = model.YearsOfExperience
            };

            await _context.ProviderProfiles.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.UserId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(ProviderProfile));
            return Errors.Failure(nameof(ProviderProfile), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid userId, UpdateProviderProfileModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderProfiles.FindAsync([userId], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderProfile), userId);

            entity.Bio = model.Bio;
            entity.YearsOfExperience = model.YearsOfExperience;
            entity.IsVerified = model.IsVerified;
            entity.AverageRating = model.AverageRating;
            entity.CompletedJobs = model.CompletedJobs;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} for user {UserId}", nameof(ProviderProfile), userId);
            return Errors.Failure(nameof(ProviderProfile), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderProfiles.FindAsync([userId], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderProfile), userId);
            _context.ProviderProfiles.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} for user {UserId}", nameof(ProviderProfile), userId);
            return Errors.Failure(nameof(ProviderProfile), nameof(DeleteAsync));
        }
    }
}
