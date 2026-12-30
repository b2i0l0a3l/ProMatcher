using Mediator;
using ProMatcher.Core.Common;
using ProMatcher.Core.Models;

namespace ProMatcher.Application.Features.Reviews.Queries.GetReviewByBookingId;

public sealed record GetReviewByBookingIdQuery(
    Guid BookingId
) : IRequest<Result<GetReviewModel>>;
