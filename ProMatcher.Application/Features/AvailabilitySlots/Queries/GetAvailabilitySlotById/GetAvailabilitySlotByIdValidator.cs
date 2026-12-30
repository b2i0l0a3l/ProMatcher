using FluentValidation;

namespace ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlotById;

public sealed class GetAvailabilitySlotByIdValidator : AbstractValidator<GetAvailabilitySlotByIdQuery>
{
    public GetAvailabilitySlotByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
