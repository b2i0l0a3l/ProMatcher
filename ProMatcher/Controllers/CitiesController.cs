using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.Cities.Commands.CreateCity;
using ProMatcher.Application.Features.Cities.Commands.DeleteCity;
using ProMatcher.Application.Features.Cities.Commands.UpdateCity;
using ProMatcher.Application.Features.Cities.Queries.GetCities;
using ProMatcher.Application.Features.Cities.Queries.GetCityById;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class CitiesController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public CitiesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetCityByIdQuery(id), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetCitiesQuery(pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCityModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateCityCommand(model), ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCityModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateCityCommand(id, model), ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteCityCommand(id), ct));
}
