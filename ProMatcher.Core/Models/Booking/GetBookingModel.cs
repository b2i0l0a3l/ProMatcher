using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Models;

public record GetBookingModel(
    Guid Id,
    Guid OfferId,
    DateTimeOffset ScheduledStart,
    DateTimeOffset ScheduledEnd,
    BookingStatus Status,
    DateTimeOffset? CompletedAt,
    DateTimeOffset CreatedAt);
