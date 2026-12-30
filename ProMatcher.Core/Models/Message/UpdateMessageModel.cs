using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateMessageModel
{
    [Required]
    public string Content { get; init; } = string.Empty;

    public bool IsRead { get; init; }
}
