using FluentValidation;

namespace ProMatcher.Application.Features.ProviderStatistics.Queries.GetProviderStatistics;

public sealed class GetProviderStatisticsValidator : AbstractValidator<GetProviderStatisticsQuery>
{
    public GetProviderStatisticsValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
