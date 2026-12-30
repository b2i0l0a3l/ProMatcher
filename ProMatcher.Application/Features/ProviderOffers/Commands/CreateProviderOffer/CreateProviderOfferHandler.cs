using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderOffers.Commands.CreateProviderOffer;

public sealed class CreateProviderOfferHandler : IRequestHandler<CreateProviderOfferCommand, Result<Guid>>
{
    private readonly IProviderOfferRepository _providerOfferRepository;

    public CreateProviderOfferHandler(IProviderOfferRepository providerOfferRepository)
    {
        _providerOfferRepository = providerOfferRepository;
    }

    public async ValueTask<Result<Guid>> Handle(
        CreateProviderOfferCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerOfferRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
