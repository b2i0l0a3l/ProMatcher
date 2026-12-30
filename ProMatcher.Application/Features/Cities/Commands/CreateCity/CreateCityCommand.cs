using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Cities.Commands.CreateCity;

public sealed record CreateCityCommand(
    CreateCityModel Model
) : IRequest<Result<int>>;
