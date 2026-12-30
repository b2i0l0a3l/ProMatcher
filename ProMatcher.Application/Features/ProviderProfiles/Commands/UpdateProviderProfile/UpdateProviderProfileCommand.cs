using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderProfiles.Commands.UpdateProviderProfile;

public sealed record UpdateProviderProfileCommand(
    Guid UserId,
    UpdateProviderProfileModel Model
) : IRequest<Result>;
