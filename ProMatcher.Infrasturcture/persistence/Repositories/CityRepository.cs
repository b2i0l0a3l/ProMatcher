using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class CityRepository : ICityRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<CityRepository> _logger;

    public CityRepository(AppDbContext context, ILogger<CityRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetCityModel>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Cities.AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new GetCityModel(c.Id, c.Name, c.Region))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(City), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(City), id);
            return Errors.Failure(nameof(City), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetCityModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Cities.AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new GetCityModel(c.Id, c.Name, c.Region))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(City));
            return Errors.Failure(nameof(City), nameof(GetAllAsync));
        }
    }

    public async Task<Result<int>> AddAsync(CreateCityModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new City
            {
                Name = model.Name,
                Region = model.Region
            };

            await _context.Cities.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(City));
            return Errors.Failure(nameof(City), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(int id, UpdateCityModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Cities.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(City), id);

            entity.Name = model.Name;
            entity.Region = model.Region;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(City), id);
            return Errors.Failure(nameof(City), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Cities.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(City), id);
            _context.Cities.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(City), id);
            return Errors.Failure(nameof(City), nameof(DeleteAsync));
        }
    }
}
