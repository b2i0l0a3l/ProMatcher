using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Entities;

public class ServiceRequest
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ServiceId { get; set; }
    public int CityId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public DateTimeOffset? PreferredDate { get; set; }
    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Open;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public User Customer { get; set; } = null!;
    public Service Service { get; set; } = null!;
    public City City { get; set; } = null!;
    public ICollection<ProviderOffer> Offers { get; set; } = new List<ProviderOffer>();
    public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
}
