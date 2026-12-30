using FluentValidation;

namespace ProMatcher.Application.Features.Cities.Commands.DeleteCity;

public sealed class DeleteCityValidator : AbstractValidator<DeleteCityCommand>
{
    public DeleteCityValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
