using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Commands.UpdateProviderLocation;

public sealed record UpdateProviderLocationCommand(
    Guid Id,
    UpdateProviderLocationModel Model
) : IRequest<Result>;
