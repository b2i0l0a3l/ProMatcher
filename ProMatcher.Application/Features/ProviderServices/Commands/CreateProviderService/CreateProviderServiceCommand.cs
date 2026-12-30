using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Commands.CreateProviderService;

public sealed record CreateProviderServiceCommand(
    CreateProviderServiceModel Model
) : IRequest<Result<(Guid ProviderId, Guid ServiceId)>>;
