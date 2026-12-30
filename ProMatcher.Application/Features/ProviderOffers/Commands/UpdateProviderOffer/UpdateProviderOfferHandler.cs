using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Commands.UpdateProviderOffer;

public sealed class UpdateProviderOfferHandler : IRequestHandler<UpdateProviderOfferCommand, Result>
{
    private readonly IProviderOfferRepository _providerOfferRepository;

    public UpdateProviderOfferHandler(IProviderOfferRepository providerOfferRepository)
    {
        _providerOfferRepository = providerOfferRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateProviderOfferCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerOfferRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
