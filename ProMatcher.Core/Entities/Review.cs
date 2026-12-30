namespace ProMatcher.Core.Entities;

public class Review
{
    public Guid Id { get; set; }
    public Guid BookingId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProviderId { get; set; }
    public short Rating { get; set; }
    public string? Comment { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public Booking Booking { get; set; } = null!;
    public User Customer { get; set; } = null!;
    public ProviderProfile Provider { get; set; } = null!;
}
