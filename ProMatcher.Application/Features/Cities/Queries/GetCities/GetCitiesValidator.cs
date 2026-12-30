using FluentValidation;

namespace ProMatcher.Application.Features.Cities.Queries.GetCities;

public sealed class GetCitiesValidator : AbstractValidator<GetCitiesQuery>
{
    public GetCitiesValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
