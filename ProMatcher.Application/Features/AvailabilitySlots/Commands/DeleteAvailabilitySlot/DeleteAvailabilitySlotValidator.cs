using FluentValidation;

namespace ProMatcher.Application.Features.AvailabilitySlots.Commands.DeleteAvailabilitySlot;

public sealed class DeleteAvailabilitySlotValidator : AbstractValidator<DeleteAvailabilitySlotCommand>
{
    public DeleteAvailabilitySlotValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
