using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateMessageModel
{
    [Required]
    public Guid ConversationId { get; init; }

    [Required]
    public Guid SenderId { get; init; }

    [Required]
    public string Content { get; init; } = string.Empty;
}
