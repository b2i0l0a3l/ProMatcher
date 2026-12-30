namespace ProMatcher.Core.Entities;

public class ProviderProfile
{
    public Guid UserId { get; set; }
    public string? Bio { get; set; }
    public int YearsOfExperience { get; set; }
    public bool IsVerified { get; set; }
    public decimal AverageRating { get; set; }
    public int CompletedJobs { get; set; }


    public User User { get; set; } = null!;
    public ICollection<ProviderService> ProviderServices { get; set; } = new List<ProviderService>();
    public ICollection<ProviderOffer> Offers { get; set; } = new List<ProviderOffer>();
    public ICollection<AvailabilitySlot> AvailabilitySlots { get; set; } = new List<AvailabilitySlot>();
    public ICollection<ProviderLocation> Locations { get; set; } = new List<ProviderLocation>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<ProviderServiceListing> ServiceListings { get; set; } = new List<ProviderServiceListing>();
    public ProviderStatistics? Statistics { get; set; }
}
