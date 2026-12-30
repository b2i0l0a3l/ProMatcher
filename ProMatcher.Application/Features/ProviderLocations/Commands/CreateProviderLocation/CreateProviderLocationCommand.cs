using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Commands.CreateProviderLocation;

public sealed record CreateProviderLocationCommand(
    CreateProviderLocationModel Model
) : IRequest<Result<Guid>>;
