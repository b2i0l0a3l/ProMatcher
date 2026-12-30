using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Commands.CreateProviderService;

public sealed class CreateProviderServiceHandler : IRequestHandler<CreateProviderServiceCommand, Result<(Guid ProviderId, Guid ServiceId)>>
{
    private readonly IProviderServiceRepository _providerServiceRepository;

    public CreateProviderServiceHandler(IProviderServiceRepository providerServiceRepository)
    {
        _providerServiceRepository = providerServiceRepository;
    }

    public async ValueTask<Result<(Guid ProviderId, Guid ServiceId)>> Handle(
        CreateProviderServiceCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
