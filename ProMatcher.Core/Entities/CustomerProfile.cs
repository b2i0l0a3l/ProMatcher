namespace ProMatcher.Core.Entities;

public class CustomerProfile
{
    public Guid UserId { get; set; }
    public string? Address { get; set; }
    public int CityId { get; set; }

    public User User { get; set; } = null!;
    public City City { get; set; } = null!;
}
