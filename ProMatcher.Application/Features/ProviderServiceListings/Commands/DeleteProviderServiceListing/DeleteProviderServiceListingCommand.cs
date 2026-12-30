using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Commands.DeleteProviderServiceListing;

public sealed record DeleteProviderServiceListingCommand(
    Guid Id
) : IRequest<Result>;
