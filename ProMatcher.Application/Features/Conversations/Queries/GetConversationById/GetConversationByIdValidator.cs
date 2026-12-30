using FluentValidation;

namespace ProMatcher.Application.Features.Conversations.Queries.GetConversationById;

public sealed class GetConversationByIdValidator : AbstractValidator<GetConversationByIdQuery>
{
    public GetConversationByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
