using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateProviderServiceModel
{
    [Range(0, double.MaxValue)]
    public decimal BasePrice { get; init; }

    public bool IsActive { get; init; }
}
