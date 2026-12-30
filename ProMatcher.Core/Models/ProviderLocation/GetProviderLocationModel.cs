namespace ProMatcher.Core.Models;

public record GetProviderLocationModel(
    Guid Id,
    Guid ProviderId,
    int CityId,
    string CityName,
    decimal Latitude,
    decimal Longitude);
