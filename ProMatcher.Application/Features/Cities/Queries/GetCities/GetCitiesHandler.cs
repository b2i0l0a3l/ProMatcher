using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Cities.Queries.GetCities;

public sealed class GetCitiesHandler : IRequestHandler<GetCitiesQuery, Result<PagedResult<GetCityModel>>>
{
    private readonly ICityRepository _cityRepository;

    public GetCitiesHandler(ICityRepository cityRepository)
    {
        _cityRepository = cityRepository;
    }

    public async ValueTask<Result<PagedResult<GetCityModel>>> Handle(
        GetCitiesQuery request,
        CancellationToken cancellationToken)
    {
        return await _cityRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
