using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateReviewModel
{
    [Required]
    public Guid BookingId { get; init; }

    [Required]
    public Guid CustomerId { get; init; }

    [Required]
    public Guid ProviderId { get; init; }

    [Range(1, 5)]
    public short Rating { get; init; }

    public string? Comment { get; init; }
}
