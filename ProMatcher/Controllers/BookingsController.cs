using Mediator;
using Microsoft.AspNetCore.Mvc;
using ProMatcher.Application.Features.Bookings.Commands.CreateBooking;
using ProMatcher.Application.Features.Bookings.Commands.DeleteBooking;
using ProMatcher.Application.Features.Bookings.Commands.UpdateBooking;
using ProMatcher.Application.Features.Bookings.Queries.GetBookingById;
using ProMatcher.Application.Features.Bookings.Queries.GetBookingByOfferId;
using ProMatcher.Application.Features.Bookings.Queries.GetBookings;
using ProMatcher.Core.Models;

namespace ProMatcher.Controllers;

[Route("api/[controller]")]
public sealed class BookingsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public BookingsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetBookingByIdQuery(id), ct));

    [HttpGet("offer/{offerId:guid}")]
    public async Task<IActionResult> GetByOfferId(Guid offerId, CancellationToken ct)
        => HandleResult(await _mediator.Send(new GetBookingByOfferIdQuery(offerId), ct));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => HandleResult(await _mediator.Send(new GetBookingsQuery(pageNumber, pageSize), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new CreateBookingCommand(model), ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBookingModel model, CancellationToken ct)
        => HandleResult(await _mediator.Send(new UpdateBookingCommand(id, model), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await _mediator.Send(new DeleteBookingCommand(id), ct));
}
