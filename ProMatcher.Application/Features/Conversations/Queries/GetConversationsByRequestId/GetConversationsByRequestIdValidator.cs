using FluentValidation;

namespace ProMatcher.Application.Features.Conversations.Queries.GetConversationsByRequestId;

public sealed class GetConversationsByRequestIdValidator : AbstractValidator<GetConversationsByRequestIdQuery>
{
    public GetConversationsByRequestIdValidator()
    {
        RuleFor(x => x.RequestId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
