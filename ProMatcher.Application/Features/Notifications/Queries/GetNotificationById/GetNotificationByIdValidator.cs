using FluentValidation;

namespace ProMatcher.Application.Features.Notifications.Queries.GetNotificationById;

public sealed class GetNotificationByIdValidator : AbstractValidator<GetNotificationByIdQuery>
{
    public GetNotificationByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
