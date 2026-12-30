using System.ComponentModel.DataAnnotations;

namespace ProMatcher.Core.Models;

public record UpdateReviewModel
{
    [Range(1, 5)]
    public short Rating { get; init; }

    public string? Comment { get; init; }
}
