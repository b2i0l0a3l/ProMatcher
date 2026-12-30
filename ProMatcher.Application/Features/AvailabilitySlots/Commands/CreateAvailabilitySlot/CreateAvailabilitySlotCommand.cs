using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Commands.CreateAvailabilitySlot;

public sealed record CreateAvailabilitySlotCommand(
    CreateAvailabilitySlotModel Model
) : IRequest<Result<Guid>>;
