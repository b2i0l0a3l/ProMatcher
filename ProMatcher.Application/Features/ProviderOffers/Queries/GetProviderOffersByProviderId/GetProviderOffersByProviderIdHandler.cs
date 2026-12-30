using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffersByProviderId;

public sealed class GetProviderOffersByProviderIdHandler : IRequestHandler<GetProviderOffersByProviderIdQuery, Result<PagedResult<GetProviderOfferModel>>>
{
    private readonly IProviderOfferRepository _providerOfferRepository;

    public GetProviderOffersByProviderIdHandler(IProviderOfferRepository providerOfferRepository)
    {
        _providerOfferRepository = providerOfferRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderOfferModel>>> Handle(
        GetProviderOffersByProviderIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerOfferRepository.GetByProviderIdAsync(
            request.ProviderId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
