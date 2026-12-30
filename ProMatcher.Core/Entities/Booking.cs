using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Entities;

public class Booking
{
    public Guid Id { get; set; }
    public Guid OfferId { get; set; }
    public DateTimeOffset ScheduledStart { get; set; }
    public DateTimeOffset ScheduledEnd { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Scheduled;
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public ProviderOffer Offer { get; set; } = null!;
    public Review? Review { get; set; }
}
