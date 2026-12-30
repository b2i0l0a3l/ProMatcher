namespace ProMatcher.Core.Models;

public record GetProviderProfileModel(
    Guid UserId,
    string? Bio,
    int YearsOfExperience,
    bool IsVerified,
    decimal AverageRating,
    int CompletedJobs);
