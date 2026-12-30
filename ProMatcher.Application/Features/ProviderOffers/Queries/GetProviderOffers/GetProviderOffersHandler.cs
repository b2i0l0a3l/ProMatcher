using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffers;

public sealed class GetProviderOffersHandler : IRequestHandler<GetProviderOffersQuery, Result<PagedResult<GetProviderOfferModel>>>
{
    private readonly IProviderOfferRepository _providerOfferRepository;

    public GetProviderOffersHandler(IProviderOfferRepository providerOfferRepository)
    {
        _providerOfferRepository = providerOfferRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderOfferModel>>> Handle(
        GetProviderOffersQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerOfferRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
