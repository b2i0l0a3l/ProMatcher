using FluentValidation;

namespace ProMatcher.Application.Features.Bookings.Queries.GetBookings;

public sealed class GetBookingsValidator : AbstractValidator<GetBookingsQuery>
{
    public GetBookingsValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
