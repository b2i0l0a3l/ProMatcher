using FluentValidation;

namespace ProMatcher.Application.Features.ProviderProfiles.Queries.GetProviderProfileByUserId;

public sealed class GetProviderProfileByUserIdValidator : AbstractValidator<GetProviderProfileByUserIdQuery>
{
    public GetProviderProfileByUserIdValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
