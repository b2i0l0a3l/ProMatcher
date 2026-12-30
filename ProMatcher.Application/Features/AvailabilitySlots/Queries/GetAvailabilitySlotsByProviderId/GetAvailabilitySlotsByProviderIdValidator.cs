using FluentValidation;

namespace ProMatcher.Application.Features.AvailabilitySlots.Queries.GetAvailabilitySlotsByProviderId;

public sealed class GetAvailabilitySlotsByProviderIdValidator : AbstractValidator<GetAvailabilitySlotsByProviderIdQuery>
{
    public GetAvailabilitySlotsByProviderIdValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
