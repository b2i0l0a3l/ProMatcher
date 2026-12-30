using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ProviderServices.Queries.GetProviderServiceById;

public sealed record GetProviderServiceByIdQuery(
    Guid ProviderId,
    Guid ServiceId
) : IRequest<Result<GetProviderServiceModel>>;
