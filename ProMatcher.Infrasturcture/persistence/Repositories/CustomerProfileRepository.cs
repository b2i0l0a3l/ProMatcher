using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class CustomerProfileRepository : ICustomerProfileRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<CustomerProfileRepository> _logger;

    public CustomerProfileRepository(AppDbContext context, ILogger<CustomerProfileRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetCustomerProfileModel>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.CustomerProfiles.AsNoTracking()
                .Where(cp => cp.UserId == userId)
                .Select(cp => new GetCustomerProfileModel(cp.UserId, cp.Address, cp.CityId, cp.City.Name))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(CustomerProfile), userId) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} for user {UserId}", nameof(CustomerProfile), userId);
            return Errors.Failure(nameof(CustomerProfile), nameof(GetByUserIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetCustomerProfileModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.CustomerProfiles.AsNoTracking()
                .OrderBy(cp => cp.UserId)
                .Select(cp => new GetCustomerProfileModel(cp.UserId, cp.Address, cp.CityId, cp.City.Name))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(CustomerProfile));
            return Errors.Failure(nameof(CustomerProfile), nameof(GetAllAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateCustomerProfileModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new CustomerProfile
            {
                UserId = model.UserId,
                Address = model.Address,
                CityId = model.CityId
            };

            await _context.CustomerProfiles.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.UserId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(CustomerProfile));
            return Errors.Failure(nameof(CustomerProfile), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid userId, UpdateCustomerProfileModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.CustomerProfiles.FindAsync([userId], ct);
            if (entity is null) return Errors.NotFound(nameof(CustomerProfile), userId);

            entity.Address = model.Address;
            entity.CityId = model.CityId;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} for user {UserId}", nameof(CustomerProfile), userId);
            return Errors.Failure(nameof(CustomerProfile), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.CustomerProfiles.FindAsync([userId], ct);
            if (entity is null) return Errors.NotFound(nameof(CustomerProfile), userId);
            _context.CustomerProfiles.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} for user {UserId}", nameof(CustomerProfile), userId);
            return Errors.Failure(nameof(CustomerProfile), nameof(DeleteAsync));
        }
    }
}
