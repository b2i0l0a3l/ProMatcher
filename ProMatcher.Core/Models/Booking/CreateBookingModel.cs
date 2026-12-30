using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateBookingModel
{
    [Required]
    public Guid OfferId { get; init; }

    [Required]
    public DateTimeOffset ScheduledStart { get; init; }

    [Required]
    public DateTimeOffset ScheduledEnd { get; init; }
}
