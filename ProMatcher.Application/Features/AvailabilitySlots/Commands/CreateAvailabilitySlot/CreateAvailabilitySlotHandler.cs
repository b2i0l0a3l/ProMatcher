using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.AvailabilitySlots.Commands.CreateAvailabilitySlot;

public sealed class CreateAvailabilitySlotHandler : IRequestHandler<CreateAvailabilitySlotCommand, Result<Guid>>
{
    private readonly IAvailabilitySlotRepository _availabilitySlotRepository;

    public CreateAvailabilitySlotHandler(IAvailabilitySlotRepository availabilitySlotRepository)
    {
        _availabilitySlotRepository = availabilitySlotRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateAvailabilitySlotCommand request,
        CancellationToken cancellationToken)
    {
        return await _availabilitySlotRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
