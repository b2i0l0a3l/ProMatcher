using FluentValidation;

namespace ProMatcher.Application.Features.ServiceCategories.Commands.DeleteServiceCategory;

public sealed class DeleteServiceCategoryValidator : AbstractValidator<DeleteServiceCategoryCommand>
{
    public DeleteServiceCategoryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
