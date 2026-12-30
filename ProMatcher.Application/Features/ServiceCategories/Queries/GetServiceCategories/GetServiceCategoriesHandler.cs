using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Queries.GetServiceCategories;

public sealed class GetServiceCategoriesHandler : IRequestHandler<GetServiceCategoriesQuery, Result<PagedResult<GetServiceCategoryModel>>>
{
    private readonly IServiceCategoryRepository _serviceCategoryRepository;

    public GetServiceCategoriesHandler(IServiceCategoryRepository serviceCategoryRepository)
    {
        _serviceCategoryRepository = serviceCategoryRepository;
    }

    public async ValueTask<Result<PagedResult<GetServiceCategoryModel>>> Handle(
        GetServiceCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        return await _serviceCategoryRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
