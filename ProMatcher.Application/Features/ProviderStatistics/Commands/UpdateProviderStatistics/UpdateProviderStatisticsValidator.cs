using FluentValidation;

namespace ProMatcher.Application.Features.ProviderStatistics.Commands.UpdateProviderStatistics;

public sealed class UpdateProviderStatisticsValidator : AbstractValidator<UpdateProviderStatisticsCommand>
{
    public UpdateProviderStatisticsValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.Model).NotNull();
    }
}
