using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Cities.Queries.GetCityById;

public sealed record GetCityByIdQuery(
    int Id
) : IRequest<Result<GetCityModel>>;
