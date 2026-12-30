using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Commands.UpdateServiceCategory;

public sealed record UpdateServiceCategoryCommand(
    int Id,
    UpdateServiceCategoryModel Model
) : IRequest<Result>;
