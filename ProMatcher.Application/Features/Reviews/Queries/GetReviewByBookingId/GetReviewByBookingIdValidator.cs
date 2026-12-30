using FluentValidation;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviewByBookingId;

public sealed class GetReviewByBookingIdValidator : AbstractValidator<GetReviewByBookingIdQuery>
{
    public GetReviewByBookingIdValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
    }
}
