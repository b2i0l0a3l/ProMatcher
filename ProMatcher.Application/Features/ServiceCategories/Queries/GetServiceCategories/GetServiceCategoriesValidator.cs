using FluentValidation;

namespace ProMatcher.Application.Features.ServiceCategories.Queries.GetServiceCategories;

public sealed class GetServiceCategoriesValidator : AbstractValidator<GetServiceCategoriesQuery>
{
    public GetServiceCategoriesValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
