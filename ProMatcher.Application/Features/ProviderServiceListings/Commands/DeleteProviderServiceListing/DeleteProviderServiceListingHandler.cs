using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Commands.DeleteProviderServiceListing;

public sealed class DeleteProviderServiceListingHandler : IRequestHandler<DeleteProviderServiceListingCommand, Result>
{
    private readonly IProviderServiceListingRepository _providerServiceListingRepository;

    public DeleteProviderServiceListingHandler(IProviderServiceListingRepository providerServiceListingRepository)
    {
        _providerServiceListingRepository = providerServiceListingRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteProviderServiceListingCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceListingRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
