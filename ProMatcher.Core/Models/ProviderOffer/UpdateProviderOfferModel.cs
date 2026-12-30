using System.ComponentModel.DataAnnotations;
using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Models;

public record UpdateProviderOfferModel
{
    [Range(0, double.MaxValue)]
    public decimal Price { get; init; }

    [Range(1, int.MaxValue)]
    public int EstimatedDuration { get; init; }

    public string? Message { get; init; }

    [Required]
    public OfferStatus Status { get; init; }
}
