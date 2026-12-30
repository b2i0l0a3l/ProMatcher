using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Commands.UpdateServiceCategory;

public sealed class UpdateServiceCategoryHandler : IRequestHandler<UpdateServiceCategoryCommand, Result>
{
    private readonly IServiceCategoryRepository _serviceCategoryRepository;

    public UpdateServiceCategoryHandler(IServiceCategoryRepository serviceCategoryRepository)
    {
        _serviceCategoryRepository = serviceCategoryRepository;
    }

    public async ValueTask<Result> Handle(
        UpdateServiceCategoryCommand request,
        CancellationToken cancellationToken)
    {
        return await _serviceCategoryRepository.UpdateAsync(
            request.Id,
            request.Model,
            cancellationToken);
    }
}
