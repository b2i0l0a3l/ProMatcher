using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Commands.CreateServiceCategory;

public sealed record CreateServiceCategoryCommand(
    CreateServiceCategoryModel Model
) : IRequest<Result<int>>;
