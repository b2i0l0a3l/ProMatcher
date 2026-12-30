namespace ProMatcher.Core.Models;

public record GetReviewModel(
    Guid Id,
    Guid BookingId,
    Guid CustomerId,
    Guid ProviderId,
    short Rating,
    string? Comment,
    DateTimeOffset CreatedAt);
