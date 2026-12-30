using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Commands.UpdateCustomerProfile;

public sealed record UpdateCustomerProfileCommand(
    Guid UserId,
    UpdateCustomerProfileModel Model
) : IRequest<Result>;
