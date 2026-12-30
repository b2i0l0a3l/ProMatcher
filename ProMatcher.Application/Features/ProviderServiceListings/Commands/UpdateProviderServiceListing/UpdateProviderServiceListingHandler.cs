using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Commands.UpdateProviderServiceListing;

public sealed class UpdateProviderServiceListingHandler : IRequestHandler<UpdateProviderServiceListingCommand, Result>
{
    private readonly IProviderServiceListingRepository _providerServiceListingRepository;

    public UpdateProviderServiceListingHandler(IProviderServiceListingRepository providerServiceListingRepository)
    {
        _providerServiceListingRepository = providerServiceListingRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateProviderServiceListingCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceListingRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
