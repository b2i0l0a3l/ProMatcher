using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Commands.DeleteProviderService;

public sealed record DeleteProviderServiceCommand(
    Guid ProviderId,
    Guid ServiceId
) : IRequest<Result>;
