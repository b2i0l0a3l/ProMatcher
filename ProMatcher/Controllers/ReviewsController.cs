using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.Reviews.Commands.CreateReview;
using ProMatcher.Application.Features.Reviews.Commands.DeleteReview;
using ProMatcher.Application.Features.Reviews.Commands.UpdateReview;
using ProMatcher.Application.Features.Reviews.Queries.GetReviewByBookingId;
using ProMatcher.Application.Features.Reviews.Queries.GetReviewById;
using ProMatcher.Application.Features.Reviews.Queries.GetReviews;
using ProMatcher.Application.Features.Reviews.Queries.GetReviewsByProviderId;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class ReviewsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ReviewsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetReviewByIdQuery(id), ct));

    [HttpGet("booking/{bookingId:guid}")]
    public async Task<IActionResult> GetByBookingId(Guid bookingId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetReviewByBookingIdQuery(bookingId), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetReviewsQuery(pageNumber, pageSize), ct));

    [HttpGet("provider/{providerId:guid}")]
    public async Task<IActionResult> GetByProviderId(Guid providerId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetReviewsByProviderIdQuery(providerId, pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateReviewCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReviewModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateReviewCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteReviewCommand(id), ct));
}
