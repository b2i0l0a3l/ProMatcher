using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Commands.UpdateAvailabilitySlot;

public sealed class UpdateAvailabilitySlotHandler : IRequestHandler<UpdateAvailabilitySlotCommand, Result>
{
    private readonly IAvailabilitySlotRepository _availabilitySlotRepository;

    public UpdateAvailabilitySlotHandler(IAvailabilitySlotRepository availabilitySlotRepository)
    {
        _availabilitySlotRepository = availabilitySlotRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateAvailabilitySlotCommand request,
        CancellationToken cancellationToken)
    {
        return await _availabilitySlotRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
