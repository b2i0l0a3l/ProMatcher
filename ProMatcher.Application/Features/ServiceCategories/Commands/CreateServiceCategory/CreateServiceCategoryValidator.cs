using FluentValidation;

namespace ProMatcher.Application.Features.ServiceCategories.Commands.CreateServiceCategory;

public sealed class CreateServiceCategoryValidator : AbstractValidator<CreateServiceCategoryCommand>
{
    public CreateServiceCategoryValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
