using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderProfiles.Commands.DeleteProviderProfile;

public sealed record DeleteProviderProfileCommand(
    Guid UserId
) : IRequest<Result>;
