using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Models;

public record GetProviderOfferModel(
    Guid Id,
    Guid RequestId,
    Guid ProviderId,
    decimal Price,
    int EstimatedDuration,
    string? Message,
    OfferStatus Status,
    DateTimeOffset CreatedAt);
