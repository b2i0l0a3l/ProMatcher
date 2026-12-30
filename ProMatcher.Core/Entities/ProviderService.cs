namespace ProMatcher.Core.Entities;

public class ProviderService
{
    public Guid ProviderId { get; set; }
    public Guid ServiceId { get; set; }
    public decimal BasePrice { get; set; }
    public bool IsActive { get; set; } = true;

    public ProviderProfile Provider { get; set; } = null!;
    public Service Service { get; set; } = null!;
}
