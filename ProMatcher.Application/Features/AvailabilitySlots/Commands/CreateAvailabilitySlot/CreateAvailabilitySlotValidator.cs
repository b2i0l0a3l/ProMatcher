using FluentValidation;

namespace ProMatcher.Application.Features.AvailabilitySlots.Commands.CreateAvailabilitySlot;

public sealed class CreateAvailabilitySlotValidator : AbstractValidator<CreateAvailabilitySlotCommand>
{
    public CreateAvailabilitySlotValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
