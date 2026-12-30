using FluentValidation;

namespace ProMatcher.Application.Features.Users.Queries.GetUserByEmail;

public sealed class GetUserByEmailValidator : AbstractValidator<GetUserByEmailQuery>
{
    public GetUserByEmailValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
    }
}
