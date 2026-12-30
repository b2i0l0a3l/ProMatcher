using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Enums;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ServiceRequestRepository : IServiceRequestRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ServiceRequestRepository> _logger;

    public ServiceRequestRepository(AppDbContext context, ILogger<ServiceRequestRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetServiceRequestModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.ServiceRequests.AsNoTracking()
                .Where(sr => sr.Id == id)
                .Select(sr => new GetServiceRequestModel(sr.Id, sr.CustomerId, sr.ServiceId, sr.Service.Name, sr.CityId, sr.City.Name, sr.Title, sr.Description, sr.BudgetMin, sr.BudgetMax, sr.PreferredDate, sr.Status, sr.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(ServiceRequest), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(ServiceRequest), id);
            return Errors.Failure(nameof(ServiceRequest), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetServiceRequestModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ServiceRequests.AsNoTracking()
                .OrderByDescending(sr => sr.CreatedAt)
                .Select(sr => new GetServiceRequestModel(sr.Id, sr.CustomerId, sr.ServiceId, sr.Service.Name, sr.CityId, sr.City.Name, sr.Title, sr.Description, sr.BudgetMin, sr.BudgetMax, sr.PreferredDate, sr.Status, sr.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(ServiceRequest));
            return Errors.Failure(nameof(ServiceRequest), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetServiceRequestModel>>> GetByCustomerIdAsync(Guid customerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ServiceRequests.AsNoTracking()
                .Where(sr => sr.CustomerId == customerId)
                .OrderByDescending(sr => sr.CreatedAt)
                .Select(sr => new GetServiceRequestModel(sr.Id, sr.CustomerId, sr.ServiceId, sr.Service.Name, sr.CityId, sr.City.Name, sr.Title, sr.Description, sr.BudgetMin, sr.BudgetMax, sr.PreferredDate, sr.Status, sr.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for customer {CustomerId}", nameof(ServiceRequest), customerId);
            return Errors.Failure(nameof(ServiceRequest), nameof(GetByCustomerIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateServiceRequestModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new ServiceRequest
            {
                Id = Guid.NewGuid(),
                CustomerId = model.CustomerId,
                ServiceId = model.ServiceId,
                CityId = model.CityId,
                Title = model.Title,
                Description = model.Description,
                BudgetMin = model.BudgetMin,
                BudgetMax = model.BudgetMax,
                PreferredDate = model.PreferredDate,
                Status = ServiceRequestStatus.Open,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _context.ServiceRequests.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(ServiceRequest));
            return Errors.Failure(nameof(ServiceRequest), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateServiceRequestModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ServiceRequests.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ServiceRequest), id);

            entity.CityId = model.CityId;
            entity.Title = model.Title;
            entity.Description = model.Description;
            entity.BudgetMin = model.BudgetMin;
            entity.BudgetMax = model.BudgetMax;
            entity.PreferredDate = model.PreferredDate;
            entity.Status = model.Status;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(ServiceRequest), id);
            return Errors.Failure(nameof(ServiceRequest), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ServiceRequests.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ServiceRequest), id);
            _context.ServiceRequests.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(ServiceRequest), id);
            return Errors.Failure(nameof(ServiceRequest), nameof(DeleteAsync));
        }
    }
}
