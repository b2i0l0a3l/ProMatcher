using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Commands.DeleteAvailabilitySlot;

public sealed record DeleteAvailabilitySlotCommand(
    Guid Id
) : IRequest<Result>;
