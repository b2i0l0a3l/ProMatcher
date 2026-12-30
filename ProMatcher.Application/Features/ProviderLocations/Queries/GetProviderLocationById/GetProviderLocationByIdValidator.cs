using FluentValidation;

namespace ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocationById;

public sealed class GetProviderLocationByIdValidator : AbstractValidator<GetProviderLocationByIdQuery>
{
    public GetProviderLocationByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
