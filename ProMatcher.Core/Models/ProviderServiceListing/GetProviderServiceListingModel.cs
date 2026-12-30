namespace ProMatcher.Core.Models;

public record GetProviderServiceListingModel(
    Guid Id,
    Guid ProviderId,
    Guid ServiceId,
    string ServiceName,
    string Title,
    string? Description,
    decimal Price,
    int EstimatedDurationMinutes,
    bool IsActive);
