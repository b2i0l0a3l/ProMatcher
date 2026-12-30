using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Services.Queries.GetServiceById;

public sealed record GetServiceByIdQuery(
    Guid Id
) : IRequest<Result<GetServiceModel>>;
