using System.ComponentModel.DataAnnotations;
using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Models;

public record UpdateBookingModel
{
    [Required]
    public DateTimeOffset ScheduledStart { get; init; }

    [Required]
    public DateTimeOffset ScheduledEnd { get; init; }

    [Required]
    public BookingStatus Status { get; init; }

    public DateTimeOffset? CompletedAt { get; init; }
}
