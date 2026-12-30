namespace ProMatcher.Core.Models;

public record GetNotificationModel(
    Guid Id,
    Guid UserId,
    string Title,
    string Message,
    string Type,
    bool IsRead,
    DateTimeOffset CreatedAt);
