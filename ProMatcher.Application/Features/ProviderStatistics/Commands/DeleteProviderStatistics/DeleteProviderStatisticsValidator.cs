using FluentValidation;

namespace ProMatcher.Application.Features.ProviderStatistics.Commands.DeleteProviderStatistics;

public sealed class DeleteProviderStatisticsValidator : AbstractValidator<DeleteProviderStatisticsCommand>
{
    public DeleteProviderStatisticsValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
    }
}
