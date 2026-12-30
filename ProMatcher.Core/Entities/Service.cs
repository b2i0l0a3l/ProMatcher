namespace ProMatcher.Core.Entities;

public class Service
{
    public Guid Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }


    public ServiceCategory Category { get; set; } = null!;
    public ICollection<ProviderService> ProviderServices { get; set; } = new List<ProviderService>();
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    public ICollection<ProviderServiceListing> ServiceListings { get; set; } = new List<ProviderServiceListing>();
}
