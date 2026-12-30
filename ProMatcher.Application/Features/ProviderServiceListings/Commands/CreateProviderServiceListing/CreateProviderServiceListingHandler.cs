using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServiceListings.Commands.CreateProviderServiceListing;

public sealed class CreateProviderServiceListingHandler : IRequestHandler<CreateProviderServiceListingCommand, Result<Guid>>
{
    private readonly IProviderServiceListingRepository _providerServiceListingRepository;

    public CreateProviderServiceListingHandler(IProviderServiceListingRepository providerServiceListingRepository)
    {
        _providerServiceListingRepository = providerServiceListingRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateProviderServiceListingCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceListingRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
