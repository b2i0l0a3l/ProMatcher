using FluentValidation;

namespace ProMatcher.Application.Features.ServiceRequests.Queries.GetServiceRequestById;

public sealed class GetServiceRequestByIdValidator : AbstractValidator<GetServiceRequestByIdQuery>
{
    public GetServiceRequestByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
