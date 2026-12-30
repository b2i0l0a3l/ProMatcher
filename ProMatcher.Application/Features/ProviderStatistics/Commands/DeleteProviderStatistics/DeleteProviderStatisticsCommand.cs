using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderStatistics.Commands.DeleteProviderStatistics;

public sealed record DeleteProviderStatisticsCommand(
    Guid ProviderId
) : IRequest<Result>;
