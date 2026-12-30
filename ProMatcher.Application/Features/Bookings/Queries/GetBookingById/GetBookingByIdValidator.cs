using FluentValidation;

namespace ProMatcher.Application.Features.Bookings.Queries.GetBookingById;

public sealed class GetBookingByIdValidator : AbstractValidator<GetBookingByIdQuery>
{
    public GetBookingByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
