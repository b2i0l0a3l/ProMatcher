using FluentValidation;

namespace ProMatcher.Application.Features.Bookings.Commands.DeleteBooking;

public sealed class DeleteBookingValidator : AbstractValidator<DeleteBookingCommand>
{
    public DeleteBookingValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
