using FluentValidation;

namespace ProMatcher.Application.Features.ServiceCategories.Queries.GetServiceCategoryById;

public sealed class GetServiceCategoryByIdValidator : AbstractValidator<GetServiceCategoryByIdQuery>
{
    public GetServiceCategoryByIdValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
