using System.ComponentModel.DataAnnotations;
using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Models;

public record CreateUserModel
{
    [Required, EmailAddress, MaxLength(255)]
    public string Email { get; init; } = string.Empty;

    [Required, MaxLength(255)]
    public string PasswordHash { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Phone, MaxLength(20)]
    public string? PhoneNumber { get; init; }

    [Required]
    public UserRole Role { get; init; }
}
