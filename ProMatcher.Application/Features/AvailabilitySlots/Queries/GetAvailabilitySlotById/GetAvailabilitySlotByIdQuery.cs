using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlotById;

public sealed record GetAvailabilitySlotByIdQuery(
    Guid Id
) : IRequest<Result<GetAvailabilitySlotModel>>;
