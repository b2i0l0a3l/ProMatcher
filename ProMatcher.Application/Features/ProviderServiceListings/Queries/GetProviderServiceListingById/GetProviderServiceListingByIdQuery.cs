using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Queries.GetProviderServiceListingById;

public sealed record GetProviderServiceListingByIdQuery(
    Guid Id
) : IRequest<Result<GetProviderServiceListingModel>>;
