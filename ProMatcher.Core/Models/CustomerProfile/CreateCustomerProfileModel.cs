using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateCustomerProfileModel
{
    [Required]
    public Guid UserId { get; init; }

    public string? Address { get; init; }

    [Required]
    public int CityId { get; init; }
}
