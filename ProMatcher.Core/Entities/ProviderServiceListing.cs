
namespace ProMatcher.Core.Entities
{
    public class ProviderServiceListing
    {
        public Guid Id { get; set; }
        public Guid ProviderId { get; set; }
        public ProviderProfile? Provider { get; set; }
        public Guid ServiceId { get; set; }
        public Service? Service { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int EstimatedDurationMinutes { get; set; }
        public bool IsActive { get; set; }
    }
}
