using FluentValidation;

namespace ProMatcher.Application.Features.Services.Queries.GetServiceById;

public sealed class GetServiceByIdValidator : AbstractValidator<GetServiceByIdQuery>
{
    public GetServiceByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
