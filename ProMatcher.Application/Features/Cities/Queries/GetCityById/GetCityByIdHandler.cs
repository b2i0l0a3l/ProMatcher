using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Cities.Queries.GetCityById;

public sealed class GetCityByIdHandler : IRequestHandler<GetCityByIdQuery, Result<GetCityModel>>
{
    private readonly ICityRepository _cityRepository;

    public GetCityByIdHandler(ICityRepository cityRepository)
    {
        _cityRepository = cityRepository;
    }

    public async ValueTask<Result<GetCityModel>> Handle(
        GetCityByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _cityRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
