using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Commands.DeleteServiceCategory;

public sealed record DeleteServiceCategoryCommand(
    int Id
) : IRequest<Result>;
