namespace ProMatcher.Core.Models;

public record GetProviderStatisticsModel(
    Guid ProviderId,
    int TotalBookings,
    int CompletedBookings,
    int CancelledBookings,
    decimal CompletionRate,
    decimal CancellationRate,
    int TotalReviews,
    decimal AverageRating,
    DateTimeOffset UpdatedAt);
