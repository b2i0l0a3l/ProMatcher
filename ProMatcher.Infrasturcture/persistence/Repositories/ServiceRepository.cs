using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ServiceRepository> _logger;

    public ServiceRepository(AppDbContext context, ILogger<ServiceRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetServiceModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Services.AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new GetServiceModel(s.Id, s.CategoryId, s.Category.Name, s.Name, s.Description))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(Service), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(Service), id);
            return Errors.Failure(nameof(Service), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetServiceModel>>> GetAllAsync(string? name,int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            var query = _context.Services
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(s => s.Name == name);
            }

            return await query
                .OrderBy(s => s.Name)
                .ThenBy(s => s.Id)
                .Select(s => new GetServiceModel(
                    s.Id,
                    s.CategoryId,
                    s.Category.Name,
                    s.Name,
                    s.Description))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(Service));
            return Errors.Failure(nameof(Service), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetServiceModel>>> GetByCategoryIdAsync(int categoryId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Services.AsNoTracking()
                .Where(s => s.CategoryId == categoryId)
                .OrderBy(s => s.Name)
                .Select(s => new GetServiceModel(s.Id, s.CategoryId, s.Category.Name, s.Name, s.Description))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for category {CategoryId}", nameof(Service), categoryId);
            return Errors.Failure(nameof(Service), nameof(GetByCategoryIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateServiceModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new Service
            {
                Id = Guid.NewGuid(),
                CategoryId = model.CategoryId,
                Name = model.Name,
                Description = model.Description
            };

            await _context.Services.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(Service));
            return Errors.Failure(nameof(Service), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateServiceModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Services.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Service), id);

            entity.CategoryId = model.CategoryId;
            entity.Name = model.Name;
            entity.Description = model.Description;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(Service), id);
            return Errors.Failure(nameof(Service), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Services.FindAsync([id], ct);
            if(entity == null) return Errors.NotFound(nameof(Service), id);
            _context.Services.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(Service), id);
            return Errors.Failure(nameof(Service), nameof(DeleteAsync));
        }
    }
}
