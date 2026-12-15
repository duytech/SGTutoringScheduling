using Microsoft.AspNetCore.Mvc;
using TutoringScheduling.Api.Extensions;
using TutoringScheduling.Application;

namespace TutoringScheduling.Api.Controllers;

[ApiController]
[Route("api/conflicts")]
public sealed class ConflictsController(IScheduleService scheduleService) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> GetConflicts(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        var result = await scheduleService.GetConflictsAsync(from, to, cancellationToken);
        return result.ToHttpResult();
    }
}
