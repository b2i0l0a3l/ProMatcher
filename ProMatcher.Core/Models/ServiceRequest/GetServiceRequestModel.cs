using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Models;

public record GetServiceRequestModel(
    Guid Id,
    Guid CustomerId,
    Guid ServiceId,
    string ServiceName,
    int CityId,
    string CityName,
    string Title,
    string Description,
    decimal? BudgetMin,
    decimal? BudgetMax,
    DateTimeOffset? PreferredDate,
    ServiceRequestStatus Status,
    DateTimeOffset CreatedAt);
