using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Messages.Queries.GetMessageById;

public sealed record GetMessageByIdQuery(
    Guid Id
) : IRequest<Result<GetMessageModel>>;
