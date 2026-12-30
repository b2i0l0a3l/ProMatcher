using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateServiceCategoryModel
{
    [Required, MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }
}
