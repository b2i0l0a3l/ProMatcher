using FluentValidation;

namespace ProMatcher.Application.Features.Cities.Commands.UpdateCity;

public sealed class UpdateCityValidator : AbstractValidator<UpdateCityCommand>
{
    public UpdateCityValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Model).NotNull();
    }
}
