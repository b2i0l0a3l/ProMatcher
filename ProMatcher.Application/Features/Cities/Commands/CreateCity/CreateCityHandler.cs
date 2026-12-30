using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Cities.Commands.CreateCity;

public sealed class CreateCityHandler : IRequestHandler<CreateCityCommand, Result<int>>
{
    private readonly ICityRepository _cityRepository;

    public CreateCityHandler(ICityRepository cityRepository)
    {
        _cityRepository = cityRepository;
    }

    public async ValueTask<Result<int>> Handle(
        CreateCityCommand request,
        CancellationToken cancellationToken)
    {
        return await _cityRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
