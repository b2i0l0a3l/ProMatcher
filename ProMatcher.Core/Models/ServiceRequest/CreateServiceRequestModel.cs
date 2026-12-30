using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record CreateServiceRequestModel
{
    [Required]
    public Guid CustomerId { get; init; }

    [Required]
    public Guid ServiceId { get; init; }

    [Required]
    public int CityId { get; init; }

    [Required, MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [Required]
    public string Description { get; init; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal? BudgetMin { get; init; }

    [Range(0, double.MaxValue)]
    public decimal? BudgetMax { get; init; }

    public DateTimeOffset? PreferredDate { get; init; }
}
