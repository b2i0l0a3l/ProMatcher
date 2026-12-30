namespace ProMatcher.Core.Models;

public record GetMessageModel(
    Guid Id,
    Guid ConversationId,
    Guid SenderId,
    string Content,
    bool IsRead,
    DateTimeOffset SentAt);
