using FluentValidation;

namespace ProMatcher.Application.Features.Bookings.Commands.UpdateBooking;

public sealed class UpdateBookingValidator : AbstractValidator<UpdateBookingCommand>
{
    public UpdateBookingValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
