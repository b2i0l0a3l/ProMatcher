using FluentValidation;

namespace ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequests;

public sealed class GetServiceRequestsValidator : AbstractValidator<GetServiceRequestsQuery>
{
    public GetServiceRequestsValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
