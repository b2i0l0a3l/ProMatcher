using FluentValidation;

namespace ProMatcher.Application.Features.Bookings.Queries.GetBookingByOfferId;

public sealed class GetBookingByOfferIdValidator : AbstractValidator<GetBookingByOfferIdQuery>
{
    public GetBookingByOfferIdValidator()
    {
        RuleFor(x => x.OfferId).NotEmpty();
    }
}
