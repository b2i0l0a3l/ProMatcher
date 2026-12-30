using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateProviderStatisticsModel
{
    [Range(0, int.MaxValue)]
    public int TotalBookings { get; init; }

    [Range(0, int.MaxValue)]
    public int CompletedBookings { get; init; }

    [Range(0, int.MaxValue)]
    public int CancelledBookings { get; init; }

    [Range(0, 100)]
    public decimal CompletionRate { get; init; }

    [Range(0, 100)]
    public decimal CancellationRate { get; init; }

    [Range(0, int.MaxValue)]
    public int TotalReviews { get; init; }

    [Range(0, 5)]
    public decimal AverageRating { get; init; }
}
