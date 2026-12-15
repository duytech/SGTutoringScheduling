using Microsoft.AspNetCore.Mvc;
using TutoringScheduling.Api.Contracts;
using TutoringScheduling.Api.Extensions;
using TutoringScheduling.Application;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController(
    IMoveBookingService moveBookingService,
    IScheduleService scheduleService) : ControllerBase
{
    [HttpPost("{id}/move")]
    public async Task<IResult> Move(string id, MoveBookingRequest request, CancellationToken cancellationToken)
    {
        var result = await moveBookingService.MoveAsync(id, request, cancellationToken);

        // Every other outcome fits the shared envelope; a blocking clash carries
        // its conflicts too (mirrors the old MoveRejectedResponse contract), so it
        // gets its own shape rather than growing the shared ApiError. Status is
        // still 200 — the client tells this apart from success via error.code.
        if (result.Error is MoveConflictError conflictError)
        {
            return Results.Ok(new
            {
                data = (MoveBookingResponse?)null,
                error = new ApiConflictError(conflictError.Code, conflictError.Message, conflictError.Conflicts),
            });
        }

        return result.ToHttpResult();
    }

    [HttpGet("{id}/history")]
    public async Task<IResult> GetHistory(string id, CancellationToken cancellationToken)
    {
        var result = await scheduleService.GetBookingHistoryAsync(id, cancellationToken);
        return result.ToHttpResult();
    }
}
