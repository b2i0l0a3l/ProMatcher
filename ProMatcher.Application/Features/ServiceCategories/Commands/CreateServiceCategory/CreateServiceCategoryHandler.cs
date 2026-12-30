using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Commands.CreateServiceCategory;

public sealed class CreateServiceCategoryHandler : IRequestHandler<CreateServiceCategoryCommand, Result<int>>
{
    private readonly IServiceCategoryRepository _serviceCategoryRepository;

    public CreateServiceCategoryHandler(IServiceCategoryRepository serviceCategoryRepository)
    {
        _serviceCategoryRepository = serviceCategoryRepository;
    }

    public async ValueTask<Result<int>> Handle(
        CreateServiceCategoryCommand request,
        CancellationToken cancellationToken)
    {
        return await _serviceCategoryRepository.AddAsync(
            request.Model,
            cancellationToken);
    }
}
