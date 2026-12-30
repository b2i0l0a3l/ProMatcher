using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateAvailabilitySlotModel
{
    [Required]
    public DateTimeOffset StartAt { get; init; }

    [Required]
    public DateTimeOffset EndAt { get; init; }

    public bool IsAvailable { get; init; }
}
