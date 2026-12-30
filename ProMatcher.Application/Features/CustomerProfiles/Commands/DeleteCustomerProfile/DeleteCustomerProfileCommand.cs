using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Commands.DeleteCustomerProfile;

public sealed record DeleteCustomerProfileCommand(
    Guid UserId
) : IRequest<Result>;
