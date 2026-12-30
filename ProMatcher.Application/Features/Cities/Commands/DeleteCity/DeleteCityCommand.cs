using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Cities.Commands.DeleteCity;

public sealed record DeleteCityCommand(
    int Id
) : IRequest<Result>;
