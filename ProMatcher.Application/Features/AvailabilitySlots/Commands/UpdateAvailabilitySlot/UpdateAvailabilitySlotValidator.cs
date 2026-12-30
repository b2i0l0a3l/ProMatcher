using FluentValidation;

namespace ProMatcher.Application.Features.AvailabilitySlots.Commands.UpdateAvailabilitySlot;

public sealed class UpdateAvailabilitySlotValidator : AbstractValidator<UpdateAvailabilitySlotCommand>
{
    public UpdateAvailabilitySlotValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
