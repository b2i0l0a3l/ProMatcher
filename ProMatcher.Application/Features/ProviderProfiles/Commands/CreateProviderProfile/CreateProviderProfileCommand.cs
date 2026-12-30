using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderProfiles.Commands.CreateProviderProfile;

public sealed record CreateProviderProfileCommand(
    CreateProviderProfileModel Model
) : IRequest<Result<Guid>>;
