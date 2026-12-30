using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateProviderServiceModel
{
    [Required]
    public Guid ProviderId { get; init; }

    [Required]
    public Guid ServiceId { get; init; }

    [Range(0, double.MaxValue)]
    public decimal BasePrice { get; init; }

    public bool IsActive { get; init; } = true;
}
