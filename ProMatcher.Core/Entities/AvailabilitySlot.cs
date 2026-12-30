namespace ProMatcher.Core.Entities;

public class AvailabilitySlot
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public DateTimeOffset StartAt { get; set; }
    public DateTimeOffset EndAt { get; set; }
    public bool IsAvailable { get; set; } = true;


    public ProviderProfile Provider { get; set; } = null!;
}
