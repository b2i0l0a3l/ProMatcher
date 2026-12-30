using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Queries.GetProviderLocationById;

public sealed record GetProviderLocationByIdQuery(
    Guid Id
) : IRequest<Result<GetProviderLocationModel>>;
