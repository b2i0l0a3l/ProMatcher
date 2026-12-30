using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Queries.GetServiceCategoryById;

public sealed record GetServiceCategoryByIdQuery(
    int Id
) : IRequest<Result<GetServiceCategoryModel>>;
