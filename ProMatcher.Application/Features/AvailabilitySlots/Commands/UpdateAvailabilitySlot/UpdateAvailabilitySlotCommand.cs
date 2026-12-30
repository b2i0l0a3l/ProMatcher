using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Commands.UpdateAvailabilitySlot;

public sealed record UpdateAvailabilitySlotCommand(
    Guid Id,
    UpdateAvailabilitySlotModel Model
) : IRequest<Result>;
