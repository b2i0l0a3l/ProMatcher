using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlotsByProviderId;

public sealed class GetAvailabilitySlotsByProviderIdHandler : IRequestHandler<GetAvailabilitySlotsByProviderIdQuery, Result<PagedResult<GetAvailabilitySlotModel>>>
{
    private readonly IAvailabilitySlotRepository _availabilitySlotRepository;

    public GetAvailabilitySlotsByProviderIdHandler(IAvailabilitySlotRepository availabilitySlotRepository)
    {
        _availabilitySlotRepository = availabilitySlotRepository;
    }

    public async ValueTask<Result<PagedResult<GetAvailabilitySlotModel>>> Handle(
        GetAvailabilitySlotsByProviderIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _availabilitySlotRepository.GetByProviderIdAsync(
            request.ProviderId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
