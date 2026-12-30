using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Commands.CreateService;

public sealed record CreateServiceCommand(
    CreateServiceModel Model
) : IRequest<Result<Guid>>;
