using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Queries.GetServiceCategoryById;

public sealed class GetServiceCategoryByIdHandler : IRequestHandler<GetServiceCategoryByIdQuery, Result<GetServiceCategoryModel>>
{
    private readonly IServiceCategoryRepository _serviceCategoryRepository;

    public GetServiceCategoryByIdHandler(IServiceCategoryRepository serviceCategoryRepository)
    {
        _serviceCategoryRepository = serviceCategoryRepository;
    }

    public async ValueTask<Result<GetServiceCategoryModel>> Handle(
        GetServiceCategoryByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _serviceCategoryRepository.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}
