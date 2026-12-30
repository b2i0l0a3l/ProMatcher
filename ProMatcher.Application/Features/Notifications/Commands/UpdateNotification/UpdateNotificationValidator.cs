using FluentValidation;

namespace ProMatcher.Application.Features.Notifications.Commands.UpdateNotification;

public sealed class UpdateNotificationValidator : AbstractValidator<UpdateNotificationCommand>
{
    public UpdateNotificationValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
