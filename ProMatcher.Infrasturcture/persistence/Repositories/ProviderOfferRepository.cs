using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Enums;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ProviderOfferRepository : IProviderOfferRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProviderOfferRepository> _logger;

    public ProviderOfferRepository(AppDbContext context, ILogger<ProviderOfferRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetProviderOfferModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.ProviderOffers.AsNoTracking()
                .Where(po => po.Id == id)
                .Select(po => new GetProviderOfferModel(po.Id, po.RequestId, po.ProviderId, po.Price, po.EstimatedDuration, po.Message, po.Status, po.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(ProviderOffer), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(ProviderOffer), id);
            return Errors.Failure(nameof(ProviderOffer), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderOfferModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderOffers.AsNoTracking()
                .OrderByDescending(po => po.CreatedAt)
                .Select(po => new GetProviderOfferModel(po.Id, po.RequestId, po.ProviderId, po.Price, po.EstimatedDuration, po.Message, po.Status, po.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(ProviderOffer));
            return Errors.Failure(nameof(ProviderOffer), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderOfferModel>>> GetByRequestIdAsync(Guid requestId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderOffers.AsNoTracking()
                .Where(po => po.RequestId == requestId)
                .OrderByDescending(po => po.CreatedAt)
                .Select(po => new GetProviderOfferModel(po.Id, po.RequestId, po.ProviderId, po.Price, po.EstimatedDuration, po.Message, po.Status, po.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for request {RequestId}", nameof(ProviderOffer), requestId);
            return Errors.Failure(nameof(ProviderOffer), nameof(GetByRequestIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetProviderOfferModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.ProviderOffers.AsNoTracking()
                .Where(po => po.ProviderId == providerId)
                .OrderByDescending(po => po.CreatedAt)
                .Select(po => new GetProviderOfferModel(po.Id, po.RequestId, po.ProviderId, po.Price, po.EstimatedDuration, po.Message, po.Status, po.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for provider {ProviderId}", nameof(ProviderOffer), providerId);
            return Errors.Failure(nameof(ProviderOffer), nameof(GetByProviderIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateProviderOfferModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new ProviderOffer
            {
                Id = Guid.NewGuid(),
                RequestId = model.RequestId,
                ProviderId = model.ProviderId,
                Price = model.Price,
                EstimatedDuration = model.EstimatedDuration,
                Message = model.Message,
                Status = OfferStatus.Pending,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _context.ProviderOffers.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(ProviderOffer));
            return Errors.Failure(nameof(ProviderOffer), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateProviderOfferModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderOffers.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderOffer), id);

            entity.Price = model.Price;
            entity.EstimatedDuration = model.EstimatedDuration;
            entity.Message = model.Message;
            entity.Status = model.Status;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(ProviderOffer), id);
            return Errors.Failure(nameof(ProviderOffer), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ProviderOffers.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(ProviderOffer), id);
            _context.ProviderOffers.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(ProviderOffer), id);
            return Errors.Failure(nameof(ProviderOffer), nameof(DeleteAsync));
        }
    }
}
