using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Interfaces.Repositories;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.ServiceCategories.Commands.DeleteServiceCategory;

public sealed class DeleteServiceCategoryHandler : IRequestHandler<DeleteServiceCategoryCommand, Result>
{
    private readonly IServiceCategoryRepository _serviceCategoryRepository;

    public DeleteServiceCategoryHandler(IServiceCategoryRepository serviceCategoryRepository)
    {
        _serviceCategoryRepository = serviceCategoryRepository;
    }

    public async ValueTask<Result> Handle(
        DeleteServiceCategoryCommand request,
        CancellationToken cancellationToken)
    {
        return await _serviceCategoryRepository.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}
