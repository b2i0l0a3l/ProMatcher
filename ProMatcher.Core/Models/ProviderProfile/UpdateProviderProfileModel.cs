using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateProviderProfileModel
{
    public string? Bio { get; init; }

    [Range(0, 100)]
    public int YearsOfExperience { get; init; }

    public bool IsVerified { get; init; }

    [Range(0, 5)]
    public decimal AverageRating { get; init; }

    [Range(0, int.MaxValue)]
    public int CompletedJobs { get; init; }
}
