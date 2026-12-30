using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Commands.UpdateProviderStatistics;

public sealed record UpdateProviderStatisticsCommand(
    Guid ProviderId,
    UpdateProviderStatisticsModel Model
) : IRequest<Result>;
