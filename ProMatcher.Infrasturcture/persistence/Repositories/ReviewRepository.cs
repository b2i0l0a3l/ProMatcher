using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReviewRepository> _logger;

    public ReviewRepository(AppDbContext context, ILogger<ReviewRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetReviewModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Reviews.AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new GetReviewModel(r.Id, r.BookingId, r.CustomerId, r.ProviderId, r.Rating, r.Comment, r.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(Review), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(Review), id);
            return Errors.Failure(nameof(Review), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<GetReviewModel>> GetByBookingIdAsync(Guid bookingId, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Reviews.AsNoTracking()
                .Where(r => r.BookingId == bookingId)
                .Select(r => new GetReviewModel(r.Id, r.BookingId, r.CustomerId, r.ProviderId, r.Rating, r.Comment, r.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(Review), nameof(Review.BookingId), bookingId) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} for booking {BookingId}", nameof(Review), bookingId);
            return Errors.Failure(nameof(Review), nameof(GetByBookingIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetReviewModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Reviews.AsNoTracking()
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new GetReviewModel(r.Id, r.BookingId, r.CustomerId, r.ProviderId, r.Rating, r.Comment, r.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(Review));
            return Errors.Failure(nameof(Review), nameof(GetAllAsync));
        }
    }

    public async Task<Result<PagedResult<GetReviewModel>>> GetByProviderIdAsync(Guid providerId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Reviews.AsNoTracking()
                .Where(r => r.ProviderId == providerId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new GetReviewModel(r.Id, r.BookingId, r.CustomerId, r.ProviderId, r.Rating, r.Comment, r.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} list for provider {ProviderId}", nameof(Review), providerId);
            return Errors.Failure(nameof(Review), nameof(GetByProviderIdAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateReviewModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new Review
            {
                Id = Guid.NewGuid(),
                BookingId = model.BookingId,
                CustomerId = model.CustomerId,
                ProviderId = model.ProviderId,
                Rating = model.Rating,
                Comment = model.Comment,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _context.Reviews.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(Review));
            return Errors.Failure(nameof(Review), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateReviewModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Reviews.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Review), id);

            entity.Rating = model.Rating;
            entity.Comment = model.Comment;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(Review), id);
            return Errors.Failure(nameof(Review), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Reviews.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Review), id);
            _context.Reviews.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(Review), id);
            return Errors.Failure(nameof(Review), nameof(DeleteAsync));
        }
    }
}
