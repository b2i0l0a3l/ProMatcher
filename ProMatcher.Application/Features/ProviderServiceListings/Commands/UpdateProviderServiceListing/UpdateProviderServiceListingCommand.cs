using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Commands.UpdateProviderServiceListing;

public sealed record UpdateProviderServiceListingCommand(
    Guid Id,
    UpdateProviderServiceListingModel Model
) : IRequest<Result>;
