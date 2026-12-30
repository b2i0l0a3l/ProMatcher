using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Commands.UpdateServiceRequest;

public sealed record UpdateServiceRequestCommand(
    Guid Id,
    UpdateServiceRequestModel Model
) : IRequest<Result>;
