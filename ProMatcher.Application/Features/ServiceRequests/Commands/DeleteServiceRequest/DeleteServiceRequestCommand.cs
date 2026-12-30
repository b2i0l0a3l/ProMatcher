using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Commands.DeleteServiceRequest;

public sealed record DeleteServiceRequestCommand(
    Guid Id
) : IRequest<Result>;
