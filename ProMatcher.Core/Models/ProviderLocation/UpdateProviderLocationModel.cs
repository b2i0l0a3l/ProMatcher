using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateProviderLocationModel
{
    [Range(-90, 90)]
    public decimal Latitude { get; init; }

    [Range(-180, 180)]
    public decimal Longitude { get; init; }
}
