using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateProviderOfferModel
{
    [Required]
    public Guid RequestId { get; init; }

    [Required]
    public Guid ProviderId { get; init; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; init; }

    [Range(1, int.MaxValue)]
    public int EstimatedDuration { get; init; }

    public string? Message { get; init; }
}
