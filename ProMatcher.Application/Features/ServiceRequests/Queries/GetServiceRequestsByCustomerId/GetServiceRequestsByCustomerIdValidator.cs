using FluentValidation;

namespace ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequestsByCustomerId;

public sealed class GetServiceRequestsByCustomerIdValidator : AbstractValidator<GetServiceRequestsByCustomerIdQuery>
{
    public GetServiceRequestsByCustomerIdValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
