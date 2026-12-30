using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServiceById;

public sealed class GetProviderServiceByIdValidator : AbstractValidator<GetProviderServiceByIdQuery>
{
    public GetProviderServiceByIdValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.ServiceId).NotEmpty();
    }
}
