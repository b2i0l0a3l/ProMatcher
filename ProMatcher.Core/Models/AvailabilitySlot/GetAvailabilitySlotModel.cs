namespace ProMatcher.Core.Models;

public record GetAvailabilitySlotModel(
    Guid Id,
    Guid ProviderId,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    bool IsAvailable);
