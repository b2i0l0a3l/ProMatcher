namespace ProMatcher.Core.Entities;

public class ProviderLocation
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public int CityId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public ProviderProfile Provider { get; set; } = null!;
    public City City { get; set; } = null!;
}
