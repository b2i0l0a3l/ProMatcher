using FluentValidation;

namespace ProMatcher.Application.Features.Notifications.Commands.CreateNotification;

public sealed class CreateNotificationValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
