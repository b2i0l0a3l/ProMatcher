using FluentValidation;

namespace ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlots;

public sealed class GetAvailabilitySlotsValidator : AbstractValidator<GetAvailabilitySlotsQuery>
{
    public GetAvailabilitySlotsValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
