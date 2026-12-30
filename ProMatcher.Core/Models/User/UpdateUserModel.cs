using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateUserModel
{
    [Required, MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Phone, MaxLength(20)]
    public string? PhoneNumber { get; init; }

    public bool IsActive { get; init; }
}
