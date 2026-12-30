using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateNotificationModel
{
    [Required]
    public Guid UserId { get; init; }

    [Required, MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [Required]
    public string Message { get; init; } = string.Empty;

    [Required, MaxLength(50)]
    public string Type { get; init; } = string.Empty;
}
