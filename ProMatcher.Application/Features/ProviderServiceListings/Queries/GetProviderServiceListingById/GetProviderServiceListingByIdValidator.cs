using FluentValidation;

namespace ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListingById;

public sealed class GetProviderServiceListingByIdValidator : AbstractValidator<GetProviderServiceListingByIdQuery>
{
    public GetProviderServiceListingByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
