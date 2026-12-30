using FluentValidation;

namespace ProMatcher.Application.Features.Bookings.Commands.CreateBooking;

public sealed class CreateBookingValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
