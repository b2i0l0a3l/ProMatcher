using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Commands.CreateProviderServiceListing;

public sealed record CreateProviderServiceListingCommand(
    CreateProviderServiceListingModel Model
) : IRequest<Result<Guid>>;
