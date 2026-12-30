using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.ServiceCategories.Commands.CreateServiceCategory;
using ProMatcher.Application.Features.ServiceCategories.Commands.DeleteServiceCategory;
using ProMatcher.Application.Features.ServiceCategories.Commands.UpdateServiceCategory;
using ProMatcher.Application.Features.ServiceCategories.Queries.GetServiceCategories;
using ProMatcher.Application.Features.ServiceCategories.Queries.GetServiceCategoryById;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ServiceCategoriesController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ServiceCategoriesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetServiceCategoryByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetServiceCategoriesQuery(pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServiceCategoryModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateServiceCategoryCommand(model), ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateServiceCategoryModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateServiceCategoryCommand(id, model), ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteServiceCategoryCommand(id), ct));
}
