using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlotById;

public sealed class GetAvailabilitySlotByIdHandler : IRequestHandler<GetAvailabilitySlotByIdQuery, Result<GetAvailabilitySlotModel>>
{
    private readonly IAvailabilitySlotRepository _availabilitySlotRepository;

    public GetAvailabilitySlotByIdHandler(IAvailabilitySlotRepository availabilitySlotRepository)
    {
        _availabilitySlotRepository = availabilitySlotRepository;
    }

    public async ValueTask<Result<GetAvailabilitySlotModel>> Handle(
        GetAvailabilitySlotByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _availabilitySlotRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
