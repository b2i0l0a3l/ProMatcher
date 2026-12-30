using FluentValidation;

namespace ProMatcher.Application.Features.Messages.Queries.GetMessageById;

public sealed class GetMessageByIdValidator : AbstractValidator<GetMessageByIdQuery>
{
    public GetMessageByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
