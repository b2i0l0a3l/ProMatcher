using FluentValidation;

namespace ProMatcher.Application.Features.Cities.Queries.GetCityById;

public sealed class GetCityByIdValidator : AbstractValidator<GetCityByIdQuery>
{
    public GetCityByIdValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
