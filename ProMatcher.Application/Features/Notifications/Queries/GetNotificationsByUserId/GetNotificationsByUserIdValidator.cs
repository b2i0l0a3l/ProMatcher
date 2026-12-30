using FluentValidation;

namespace ProMatcher.Application.Features.Notifications.Queries.GetNotificationsByUserId;

public sealed class GetNotificationsByUserIdValidator : AbstractValidator<GetNotificationsByUserIdQuery>
{
    public GetNotificationsByUserIdValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
