using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderLocations.Commands.DeleteProviderLocation;

public sealed record DeleteProviderLocationCommand(
    Guid Id
) : IRequest<Result>;
