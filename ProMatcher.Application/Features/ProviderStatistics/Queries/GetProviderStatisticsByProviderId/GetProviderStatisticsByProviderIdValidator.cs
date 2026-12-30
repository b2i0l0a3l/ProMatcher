using FluentValidation;

namespace ProMatcher.Application.Features.ProviderStatistics.Queries.GetProviderStatisticsByProviderId;

public sealed class GetProviderStatisticsByProviderIdValidator : AbstractValidator<GetProviderStatisticsByProviderIdQuery>
{
    public GetProviderStatisticsByProviderIdValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
    }
}
