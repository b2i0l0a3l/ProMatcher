using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.CustomerProfiles.Commands.CreateCustomerProfile;

public sealed record CreateCustomerProfileCommand(
    CreateCustomerProfileModel Model
) : IRequest<Result<Guid>>;
