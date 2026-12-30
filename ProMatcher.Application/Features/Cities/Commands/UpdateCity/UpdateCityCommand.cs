using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Cities.Commands.UpdateCity;

public sealed record UpdateCityCommand(
    int Id,
    UpdateCityModel Model
) : IRequest<Result>;
