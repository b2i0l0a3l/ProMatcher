using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateProviderServiceListingModel
{
    [Required]
    public Guid ProviderId { get; init; }

    [Required]
    public Guid ServiceId { get; init; }

    [Required, MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; init; }

    [Range(1, int.MaxValue)]
    public int EstimatedDurationMinutes { get; init; }

    public bool IsActive { get; init; } = true;
}
