using FluentValidation;

namespace ProMatcher.Application.Features.Conversations.Queries.GetConversations;

public sealed class GetConversationsValidator : AbstractValidator<GetConversationsQuery>
{
    public GetConversationsValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
