namespace ProMatcher.Core.Models;

public record GetConversationModel(
    Guid Id,
    Guid? RequestId,
    Guid CustomerId,
    Guid ProviderId,
    DateTimeOffset CreatedAt);
