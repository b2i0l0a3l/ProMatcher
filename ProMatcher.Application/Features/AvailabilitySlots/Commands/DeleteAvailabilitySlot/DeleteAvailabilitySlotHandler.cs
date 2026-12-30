using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Commands.DeleteAvailabilitySlot;

public sealed class DeleteAvailabilitySlotHandler : IRequestHandler<DeleteAvailabilitySlotCommand, Result>
{
    private readonly IAvailabilitySlotRepository _availabilitySlotRepository;

    public DeleteAvailabilitySlotHandler(IAvailabilitySlotRepository availabilitySlotRepository)
    {
        _availabilitySlotRepository = availabilitySlotRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteAvailabilitySlotCommand request,
        CancellationToken cancellationToken)
    {
        return await _availabilitySlotRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
