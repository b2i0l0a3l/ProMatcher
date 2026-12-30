namespace ProMatcher.Core.Models;

public record GetProviderServiceModel(
    Guid ProviderId,
    Guid ServiceId,
    string ServiceName,
    decimal BasePrice,
    bool IsActive);
