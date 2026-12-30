using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ProviderServiceListingRepository : IProviderServiceListingRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProviderServiceListingRepository> _logger;

    public ProviderServiceListingRepository(AppDbContext context, ILogger<ProviderServiceListingRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetProviderServiceListingModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.ProviderServiceListings.AsNoTracking()
                .Where(psl => psl.Id == id)
                .Select(psl => new GetProviderServiceListingModel(psl.Id, psl.ProviderId, psl.ServiceId, psl.Service!.Name, psl.Title, psl.Description, psl.Price, psl.EstimatedDurationMinutes, psl.IsActive))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(ProviderServiceListing), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(ProviderServiceListing), id);
            return Errors.Failure(nameof(ProviderServiceListing), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderServiceListingModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderServiceListings.AsNoTracking()
                .OrderBy(psl => psl.Title)
                .Select(psl => new GetProviderServiceListingModel(psl.Id, psl.ProviderId, psl.ServiceId, psl.Service!.Name, psl.Title, psl.Description, psl.Price, psl.EstimatedDurationMinutes, psl.IsActive))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(ProviderServiceListing));
            return Errors.Failure(nameof(ProviderServiceListing), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderServiceListingModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderServiceListings.AsNoTracking()
                .Where(psl => psl.ProviderId == providerId)
                .OrderBy(psl => psl.Title)
                .Select(psl => new GetProviderServiceListingModel(psl.Id, psl.ProviderId, psl.ServiceId, psl.Service!.Name, psl.Title, psl.Description, psl.Price, psl.EstimatedDurationMinutes, psl.IsActive))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for provider {ProviderId}", nameof(ProviderServiceListing), providerId);
            return Errors.Failure(nameof(ProviderServiceListing), nameof(GetByProviderIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateProviderServiceListingModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new ProviderServiceListing
            {
                Id = Guid.NewGuid(),
                ProviderId = model.ProviderId,
                ServiceId = model.ServiceId,
                Title = model.Title,
                Description = model.Description,
                Price = model.Price,
                EstimatedDurationMinutes = model.EstimatedDurationMinutes,
                IsActive = model.IsActive
            };

            await _context.ProviderServiceListings.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(ProviderServiceListing));
            return Errors.Failure(nameof(ProviderServiceListing), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateProviderServiceListingModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderServiceListings.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderServiceListing), id);

            entity.Title = model.Title;
            entity.Description = model.Description;
            entity.Price = model.Price;
            entity.EstimatedDurationMinutes = model.EstimatedDurationMinutes;
            entity.IsActive = model.IsActive;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(ProviderServiceListing), id);
            return Errors.Failure(nameof(ProviderServiceListing), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderServiceListings.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderServiceListing), id);
            _context.ProviderServiceListings.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(ProviderServiceListing), id);
            return Errors.Failure(nameof(ProviderServiceListing), nameof(DeleteAsync));
        }
    }
}
