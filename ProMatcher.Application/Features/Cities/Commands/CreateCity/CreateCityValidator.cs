using FluentValidation;

namespace ProMatcher.Application.Features.Cities.Commands.CreateCity;

public sealed class CreateCityValidator : AbstractValidator<CreateCityCommand>
{
    public CreateCityValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
