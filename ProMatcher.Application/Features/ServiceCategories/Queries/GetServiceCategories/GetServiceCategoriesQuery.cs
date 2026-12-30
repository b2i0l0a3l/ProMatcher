using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Queries.GetServiceCategories;

public sealed record GetServiceCategoriesQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<GetServiceCategoryModel>>>;
