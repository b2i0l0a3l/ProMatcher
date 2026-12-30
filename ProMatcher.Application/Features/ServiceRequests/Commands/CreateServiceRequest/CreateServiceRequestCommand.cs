using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceRequests.Commands.CreateServiceRequest;

public sealed record CreateServiceRequestCommand(
    CreateServiceRequestModel Model
) : IRequest<Result<Guid>>;
