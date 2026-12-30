using FluentValidation;

namespace ProMatcher.Application.Features.CustomerProfiles.Queries.GetCustomerProfileByUserId;

public sealed class GetCustomerProfileByUserIdValidator : AbstractValidator<GetCustomerProfileByUserIdQuery>
{
    public GetCustomerProfileByUserIdValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
