namespace ProMatcher.Core.Models;

public record GetServiceModel(
    Guid Id,
    int CategoryId,
    string CategoryName,
    string Name,
    string? Description);
