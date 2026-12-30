using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Cities.Commands.DeleteCity;

public sealed class DeleteCityHandler : IRequestHandler<DeleteCityCommand, Result>
{
    private readonly ICityRepository _cityRepository;

    public DeleteCityHandler(ICityRepository cityRepository)
    {
        _cityRepository = cityRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteCityCommand request,
        CancellationToken cancellationToken)
    {
        return await _cityRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
