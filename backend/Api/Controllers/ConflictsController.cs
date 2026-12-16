using Microsoft.AspNetCore.Mvc;
using TutoringScheduling.Application;
using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Api.Controllers;

[ApiController]
[Route("api/conflicts")]
public sealed class ConflictsController(IScheduleService scheduleService) : ControllerBase
{
    [HttpGet]
    public Task<Result<ConflictsResponse>> GetConflicts(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cToken)
        => scheduleService.GetConflictsAsync(from, to, cToken);
}
