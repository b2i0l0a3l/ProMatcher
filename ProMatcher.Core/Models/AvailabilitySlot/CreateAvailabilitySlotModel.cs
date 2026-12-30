using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateAvailabilitySlotModel
{
    [Required]
    public Guid ProviderId { get; init; }

    [Required]
    public DateTimeOffset StartAt { get; init; }

    [Required]
    public DateTimeOffset EndAt { get; init; }

    public bool IsAvailable { get; init; } = true;
}
