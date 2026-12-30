using FluentValidation;

namespace ProMatcher.Application.Features.ServiceCategories.Commands.UpdateServiceCategory;

public sealed class UpdateServiceCategoryValidator : AbstractValidator<UpdateServiceCategoryCommand>
{
    public UpdateServiceCategoryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Model).NotNull();
    }
}
