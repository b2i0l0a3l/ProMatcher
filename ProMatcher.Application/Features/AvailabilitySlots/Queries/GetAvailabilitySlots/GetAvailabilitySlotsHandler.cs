using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlots;

public sealed class GetAvailabilitySlotsHandler : IRequestHandler<GetAvailabilitySlotsQuery, Result<PagedResult<GetAvailabilitySlotModel>>>
{
    private readonly IAvailabilitySlotRepository _availabilitySlotRepository;

    public GetAvailabilitySlotsHandler(IAvailabilitySlotRepository availabilitySlotRepository)
    {
        _availabilitySlotRepository = availabilitySlotRepository;
    }

    public async ValueTask<Result<PagedResult<GetAvailabilitySlotModel>>> Handle(
        GetAvailabilitySlotsQuery request,
        CancellationToken cancellationToken)
    {
        return await _availabilitySlotRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
