using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ServiceCategoryRepository : IServiceCategoryRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ServiceCategoryRepository> _logger;

    public ServiceCategoryRepository(AppDbContext context, ILogger<ServiceCategoryRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetServiceCategoryModel>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.ServiceCategories.AsNoTracking()
                .Where(sc => sc.Id == id)
                .Select(sc => new GetServiceCategoryModel(sc.Id, sc.Name, sc.Description))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(ServiceCategory), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(ServiceCategory), id);
            return Errors.Failure(nameof(ServiceCategory), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetServiceCategoryModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ServiceCategories.AsNoTracking()
                .OrderBy(sc => sc.Name)
                .Select(sc => new GetServiceCategoryModel(sc.Id, sc.Name, sc.Description))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(ServiceCategory));
            return Errors.Failure(nameof(ServiceCategory), nameof(GetAllAsync));
        }
    }

    public async Task<Result<int>> AddAsync(CreateServiceCategoryModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new ServiceCategory
            {
                Name = model.Name,
                Description = model.Description
            };

            await _context.ServiceCategories.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(ServiceCategory));
            return Errors.Failure(nameof(ServiceCategory), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(int id, UpdateServiceCategoryModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ServiceCategories.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ServiceCategory), id);

            entity.Name = model.Name;
            entity.Description = model.Description;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(ServiceCategory), id);
            return Errors.Failure(nameof(ServiceCategory), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ServiceCategories.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ServiceCategory), id);
            _context.ServiceCategories.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(ServiceCategory), id);
            return Errors.Failure(nameof(ServiceCategory), nameof(DeleteAsync));
        }
    }
}
