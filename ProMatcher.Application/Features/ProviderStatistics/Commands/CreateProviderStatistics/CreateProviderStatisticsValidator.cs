using FluentValidation;

namespace ProMatcher.Application.Features.ProviderStatistics.Commands.CreateProviderStatistics;

public sealed class CreateProviderStatisticsValidator : AbstractValidator<CreateProviderStatisticsCommand>
{
    public CreateProviderStatisticsValidator()
    {
        RuleFor(x => x.Model).NotNull();
    }
}
