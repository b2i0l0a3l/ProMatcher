using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Commands.UpdateService;

public sealed record UpdateServiceCommand(
    Guid Id,
    UpdateServiceModel Model
) : IRequest<Result>;
