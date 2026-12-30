using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ProviderLocationRepository : IProviderLocationRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProviderLocationRepository> _logger;

    public ProviderLocationRepository(AppDbContext context, ILogger<ProviderLocationRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetProviderLocationModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.ProviderLocations.AsNoTracking()
                .Where(pl => pl.Id == id)
                .Select(pl => new GetProviderLocationModel(pl.Id, pl.ProviderId, pl.CityId, pl.City.Name, pl.Latitude, pl.Longitude))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(ProviderLocation), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(ProviderLocation), id);
            return Errors.Failure(nameof(ProviderLocation), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderLocationModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderLocations.AsNoTracking()
                .OrderBy(pl => pl.ProviderId)
                .ThenBy(pl => pl.CityId)
                .Select(pl => new GetProviderLocationModel(pl.Id, pl.ProviderId, pl.CityId, pl.City.Name, pl.Latitude, pl.Longitude))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(ProviderLocation));
            return Errors.Failure(nameof(ProviderLocation), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderLocationModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderLocations.AsNoTracking()
                .Where(pl => pl.ProviderId == providerId)
                .OrderBy(pl => pl.CityId)
                .Select(pl => new GetProviderLocationModel(pl.Id, pl.ProviderId, pl.CityId, pl.City.Name, pl.Latitude, pl.Longitude))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for provider {ProviderId}", nameof(ProviderLocation), providerId);
            return Errors.Failure(nameof(ProviderLocation), nameof(GetByProviderIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateProviderLocationModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new ProviderLocation
            {
                Id = Guid.NewGuid(),
                ProviderId = model.ProviderId,
                CityId = model.CityId,
                Latitude = model.Latitude,
                Longitude = model.Longitude
            };

            await _context.ProviderLocations.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(ProviderLocation));
            return Errors.Failure(nameof(ProviderLocation), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateProviderLocationModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderLocations.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderLocation), id);

            entity.Latitude = model.Latitude;
            entity.Longitude = model.Longitude;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(ProviderLocation), id);
            return Errors.Failure(nameof(ProviderLocation), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderLocations.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderLocation), id);
            _context.ProviderLocations.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(ProviderLocation), id);
            return Errors.Failure(nameof(ProviderLocation), nameof(DeleteAsync));
        }
    }
}
