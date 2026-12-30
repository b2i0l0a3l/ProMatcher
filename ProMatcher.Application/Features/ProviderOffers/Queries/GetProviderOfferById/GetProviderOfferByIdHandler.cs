using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOfferById;

public sealed class GetProviderOfferByIdHandler : IRequestHandler<GetProviderOfferByIdQuery, Result<GetProviderOfferModel>>
{
    private readonly IProviderOfferRepository _providerOfferRepository;

    public GetProviderOfferByIdHandler(IProviderOfferRepository providerOfferRepository)
    {
        _providerOfferRepository = providerOfferRepository;
    }

    public async ValueTask<Result<GetProviderOfferModel>> Handle(
        GetProviderOfferByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerOfferRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
