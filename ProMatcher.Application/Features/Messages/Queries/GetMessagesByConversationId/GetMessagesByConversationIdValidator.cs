using FluentValidation;

namespace ProMatcher.Application.Features.Messages.Queries.GetMessagesByConversationId;

public sealed class GetMessagesByConversationIdValidator : AbstractValidator<GetMessagesByConversationIdQuery>
{
    public GetMessagesByConversationIdValidator()
    {
        RuleFor(x => x.ConversationId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
