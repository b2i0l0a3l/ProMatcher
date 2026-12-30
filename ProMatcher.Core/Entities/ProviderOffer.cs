using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Entities;

public class ProviderOffer
{
    public Guid Id { get; set; }
    public Guid RequestId { get; set; }
    public Guid ProviderId { get; set; }
    public decimal Price { get; set; }
    public int EstimatedDuration { get; set; }
    public string? Message { get; set; }
    public OfferStatus Status { get; set; } = OfferStatus.Pending;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ServiceRequest Request { get; set; } = null!;
    public ProviderProfile Provider { get; set; } = null!;
    public Booking? Booking { get; set; }
}
