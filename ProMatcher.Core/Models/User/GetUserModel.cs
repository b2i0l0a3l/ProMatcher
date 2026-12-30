using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Models;

public record GetUserModel(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    UserRole Role,
    bool IsActive,
    DateTimeOffset CreatedAt);
