using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlots;

public sealed record GetAvailabilitySlotsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetAvailabilitySlotModel>>>;
