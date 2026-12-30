using FluentValidation;

namespace ProMatcher.Application.Features.Notifications.Commands.DeleteNotification;

public sealed class DeleteNotificationValidator : AbstractValidator<DeleteNotificationCommand>
{
    public DeleteNotificationValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
