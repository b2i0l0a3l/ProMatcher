using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Commands.CreateProviderStatistics;

public sealed record CreateProviderStatisticsCommand(
    CreateProviderStatisticsModel Model
) : IRequest<Result<Guid>>;
