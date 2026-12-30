using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlotsByProviderId;

public sealed record GetAvailabilitySlotsByProviderIdQuery(
    Guid ProviderId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetAvailabilitySlotModel>>>;
