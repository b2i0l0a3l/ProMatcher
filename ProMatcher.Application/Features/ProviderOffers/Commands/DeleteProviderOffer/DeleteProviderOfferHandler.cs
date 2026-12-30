using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Commands.DeleteProviderOffer;

public sealed class DeleteProviderOfferHandler : IRequestHandler<DeleteProviderOfferCommand, Result>
{
    private readonly IProviderOfferRepository _providerOfferRepository;

    public DeleteProviderOfferHandler(IProviderOfferRepository providerOfferRepository)
    {
        _providerOfferRepository = providerOfferRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteProviderOfferCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerOfferRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
