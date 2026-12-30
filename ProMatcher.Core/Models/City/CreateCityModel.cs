using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateCityModel
{
    [Required, MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string Region { get; init; } = string.Empty;
}
