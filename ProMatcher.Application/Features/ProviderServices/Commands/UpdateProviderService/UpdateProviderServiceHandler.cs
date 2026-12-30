using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Commands.UpdateProviderService;

public sealed class UpdateProviderServiceHandler : IRequestHandler<UpdateProviderServiceCommand, Result>
{
    private readonly IProviderServiceRepository _providerServiceRepository;

    public UpdateProviderServiceHandler(IProviderServiceRepository providerServiceRepository)
    {
        _providerServiceRepository = providerServiceRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateProviderServiceCommand request,
        CancellationToken cancellationToken)
    {
        return await _providerServiceRepository.UpdateAsync(
            request.ProviderId,
            request.ServiceId,
            request.Model,
            cancellationToken);
    }
}
