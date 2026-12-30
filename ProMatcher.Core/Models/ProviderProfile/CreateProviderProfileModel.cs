using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateProviderProfileModel
{
    [Required]
    public Guid UserId { get; init; }

    public string? Bio { get; init; }

    [Range(0, 100)]
    public int YearsOfExperience { get; init; }
}
