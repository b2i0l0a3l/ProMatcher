using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Commands.DeleteService;

public sealed record DeleteServiceCommand(
    Guid Id
) : IRequest<Result>;
