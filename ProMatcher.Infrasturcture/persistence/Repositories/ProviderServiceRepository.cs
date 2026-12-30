using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ProviderServiceRepository : IProviderServiceRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProviderServiceRepository> _logger;

    public ProviderServiceRepository(AppDbContext context, ILogger<ProviderServiceRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetProviderServiceModel>> GetByIdAsync(Guid providerId, Guid serviceId, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.ProviderServices.AsNoTracking()
                .Where(ps => ps.ProviderId == providerId && ps.ServiceId == serviceId)
                .Select(ps => new GetProviderServiceModel(ps.ProviderId, ps.ServiceId, ps.Service.Name, ps.BasePrice, ps.IsActive))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(ProviderService), $"{providerId}/{serviceId}") : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} for provider {ProviderId} and service {ServiceId}", nameof(ProviderService), providerId, serviceId);
            return Errors.Failure(nameof(ProviderService), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderServiceModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderServices.AsNoTracking()
                .OrderBy(ps => ps.ProviderId)
                .ThenBy(ps => ps.ServiceId)
                .Select(ps => new GetProviderServiceModel(ps.ProviderId, ps.ServiceId, ps.Service.Name, ps.BasePrice, ps.IsActive))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(ProviderService));
            return Errors.Failure(nameof(ProviderService), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderServiceModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderServices.AsNoTracking()
                .Where(ps => ps.ProviderId == providerId)
                .OrderBy(ps => ps.ServiceId)
                .Select(ps => new GetProviderServiceModel(ps.ProviderId, ps.ServiceId, ps.Service.Name, ps.BasePrice, ps.IsActive))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for provider {ProviderId}", nameof(ProviderService), providerId);
            return Errors.Failure(nameof(ProviderService), nameof(GetByProviderIdAsync));
        }
    }

    public async Task<Result<(Guid ProviderId, Guid ServiceId)>> AddAsync(CreateProviderServiceModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new ProviderService
            {
                ProviderId = model.ProviderId,
                ServiceId = model.ServiceId,
                BasePrice = model.BasePrice,
                IsActive = model.IsActive
            };

            await _context.ProviderServices.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return (entity.ProviderId, entity.ServiceId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(ProviderService));
            return Errors.Failure(nameof(ProviderService), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid providerId, Guid serviceId, UpdateProviderServiceModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderServices.FindAsync([providerId, serviceId], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderService), $"{providerId}/{serviceId}");

            entity.BasePrice = model.BasePrice;
            entity.IsActive = model.IsActive;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} for provider {ProviderId} and service {ServiceId}", nameof(ProviderService), providerId, serviceId);
            return Errors.Failure(nameof(ProviderService), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid providerId, Guid serviceId, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderServices.FindAsync([providerId, serviceId], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderService), $"{providerId}/{serviceId}");
            _context.ProviderServices.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} for provider {ProviderId} and service {ServiceId}", nameof(ProviderService), providerId, serviceId);
            return Errors.Failure(nameof(ProviderService), nameof(DeleteAsync));
        }
    }
}
