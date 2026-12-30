using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Commands.UpdateProviderService;

public sealed record UpdateProviderServiceCommand(
    Guid ProviderId,
    Guid ServiceId,
    UpdateProviderServiceModel Model
) : IRequest<Result>;
