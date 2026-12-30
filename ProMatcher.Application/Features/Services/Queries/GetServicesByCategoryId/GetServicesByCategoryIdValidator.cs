using FluentValidation;

namespace ProMatcher.Application.Features.Services.Queries.GetServicesByCategoryId;

public sealed class GetServicesByCategoryIdValidator : AbstractValidator<GetServicesByCategoryIdQuery>
{
    public GetServicesByCategoryIdValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
