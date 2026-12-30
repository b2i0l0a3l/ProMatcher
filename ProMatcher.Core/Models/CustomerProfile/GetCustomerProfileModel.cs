namespace ProMatcher.Core.Models;

public record GetCustomerProfileModel(
    Guid UserId,
    string? Address,
    int CityId,
    string CityName);
