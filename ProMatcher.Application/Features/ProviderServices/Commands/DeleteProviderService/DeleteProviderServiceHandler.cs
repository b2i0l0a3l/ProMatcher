using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Commands.DeleteProviderService;

public sealed class DeleteProviderServiceHandler : IRequestHandler<DeleteProviderServiceCommand, Result>
{
    private readonly IProviderServiceRepository _providerServiceRepository;

    public DeleteProviderServiceHandler(IProviderServiceRepository providerServiceRepository)
    {
        _providerServiceRepository = providerServiceRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteProviderServiceCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceRepository.DeleteAsync(
            request.ProviderId,
            request.ServiceId,
            cancellationToken);
    }
}
