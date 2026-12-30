using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateServiceModel
{
    [Required]
    public int CategoryId { get; init; }

    [Required, MaxLength(150)]
    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }
}
