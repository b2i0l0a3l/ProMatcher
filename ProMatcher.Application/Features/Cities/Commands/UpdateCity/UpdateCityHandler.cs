using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Cities.Commands.UpdateCity;

public sealed class UpdateCityHandler : IRequestHandler<UpdateCityCommand, Result>
{
    private readonly ICityRepository _cityRepository;

    public UpdateCityHandler(ICityRepository cityRepository)
    {
        _cityRepository = cityRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateCityCommand request,
        CancellationToken cancellationToken)
    {
        return await _cityRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
