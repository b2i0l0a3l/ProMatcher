using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderProfiles.Queries.GetProviderProfileByUserId;

public sealed record GetProviderProfileByUserIdQuery(
    Guid UserId
) : IRequest<Result<GetProviderProfileModel>>;
