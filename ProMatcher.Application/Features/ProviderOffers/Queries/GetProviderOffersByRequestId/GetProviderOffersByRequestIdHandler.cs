using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Queries.GetProviderOffersByRequestId;

public sealed class GetProviderOffersByRequestIdHandler : IRequestHandler<GetProviderOffersByRequestIdQuery, Result<PagedResult<GetProviderOfferModel>>>
{
    private readonly IProviderOfferRepository _providerOfferRepository;

    public GetProviderOffersByRequestIdHandler(IProviderOfferRepository providerOfferRepository)
    {
        _providerOfferRepository = providerOfferRepository;
    }

    public async ValueTask<Result<PagedResult<GetProviderOfferModel>>> Handle(
        GetProviderOffersByRequestIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _providerOfferRepository.GetByRequestIdAsync(
            request.RequestId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
