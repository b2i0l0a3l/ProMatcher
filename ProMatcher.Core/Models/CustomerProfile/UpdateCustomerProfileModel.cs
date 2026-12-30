using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateCustomerProfileModel
{
    public string? Address { get; init; }

    [Required]
    public int CityId { get; init; }
}
