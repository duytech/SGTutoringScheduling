using Microsoft.AspNetCore.Mvc;
using TutoringScheduling.Application;
using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController(
    IMoveBookingService moveBookingService,
    IScheduleService scheduleService) : ControllerBase
{
    [HttpGet("conflicts")]
    public Task<Result<ConflictsResponse>> GetConflicts(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cToken)
        => scheduleService.GetConflictsAsync(from, to, cToken);

    [HttpPost("{id}/move")]
    public Task<Result<MoveBookingResponse>> Move(string id, MoveBookingRequest request, CancellationToken cToken)
        => moveBookingService.MoveAsync(id, request, cToken);

    [HttpGet("{id}/history")]
    public Task<Result<BookingHistoryResponse>> GetHistory(string id, CancellationToken cToken)
        => scheduleService.GetBookingHistoryAsync(id, cToken);
}
