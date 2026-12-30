using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateConversationModel
{
    [Required]
    public Guid RequestId { get; init; }

    [Required]
    public Guid CustomerId { get; init; }

    [Required]
    public Guid ProviderId { get; init; }
}
