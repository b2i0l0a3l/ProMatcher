using System.ComponentModel.DataAnnotations;
using ProMatcher.Core.Enums;

namespace ProMatcher.Core.Models;

public record UpdateServiceRequestModel
{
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

    [Required]
    public ServiceRequestStatus Status { get; init; }
}
