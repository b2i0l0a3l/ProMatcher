using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProMatcher.Core.Common;
using ProMatcher.Core.Entities;
using ProMatcher.Core.Enums;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Infrasturcture.persistence.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<BookingRepository> _logger;

    public BookingRepository(AppDbContext context, ILogger<BookingRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetBookingModel>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Bookings.AsNoTracking()
                .Where(b => b.Id == id)
                .Select(b => new GetBookingModel(b.Id, b.OfferId, b.ScheduledStart, b.ScheduledEnd, b.Status, b.CompletedAt, b.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(Booking), id) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} with id {Id}", nameof(Booking), id);
            return Errors.Failure(nameof(Booking), nameof(GetByIdAsync));
        }
    }

    public async Task<Result<GetBookingModel>> GetByOfferIdAsync(Guid offerId, CancellationToken ct = default)
    {
        try
        {
            var result = await _context.Bookings.AsNoTracking()
                .Where(b => b.OfferId == offerId)
                .Select(b => new GetBookingModel(b.Id, b.OfferId, b.ScheduledStart, b.ScheduledEnd, b.Status, b.CompletedAt, b.CreatedAt))
                .FirstOrDefaultAsync(ct);

            return result is null ? Errors.NotFound(nameof(Booking), nameof(Booking.OfferId), offerId) : result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting {Entity} for offer {OfferId}", nameof(Booking), offerId);
            return Errors.Failure(nameof(Booking), nameof(GetByOfferIdAsync));
        }
    }

    public async Task<Result<PagedResult<GetBookingModel>>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            return await _context.Bookings.AsNoTracking()
                .OrderByDescending(b => b.CreatedAt)
                .Select(b => new GetBookingModel(b.Id, b.OfferId, b.ScheduledStart, b.ScheduledEnd, b.Status, b.CompletedAt, b.CreatedAt))
                .ToPagedResultAsync(pageNumber, pageSize, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged {Entity} list", nameof(Booking));
            return Errors.Failure(nameof(Booking), nameof(GetAllAsync));
        }
    }

    public async Task<Result<Guid>> AddAsync(CreateBookingModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = new Booking
            {
                Id = Guid.NewGuid(),
                OfferId = model.OfferId,
                ScheduledStart = model.ScheduledStart,
                ScheduledEnd = model.ScheduledEnd,
                Status = BookingStatus.Scheduled,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _context.Bookings.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);

            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {Entity}", nameof(Booking));
            return Errors.Failure(nameof(Booking), nameof(AddAsync));
        }
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateBookingModel model, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Bookings.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Booking), id);

            entity.ScheduledStart = model.ScheduledStart;
            entity.ScheduledEnd = model.ScheduledEnd;
            entity.Status = model.Status;
            entity.CompletedAt = model.CompletedAt;

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {Entity} with id {Id}", nameof(Booking), id);
            return Errors.Failure(nameof(Booking), nameof(UpdateAsync));
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.Bookings.FindAsync([id], ct);
            if (entity is null) return Errors.NotFound(nameof(Booking), id);
            _context.Bookings.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {Entity} with id {Id}", nameof(Booking), id);
            return Errors.Failure(nameof(Booking), nameof(DeleteAsync));
        }
    }
}
