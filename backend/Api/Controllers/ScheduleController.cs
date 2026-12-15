using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TutoringScheduling.Api.Extensions;
using TutoringScheduling.Application;

namespace TutoringScheduling.Api.Controllers;

[ApiController]
[Route("api/schedule")]
public sealed class ScheduleController(IScheduleService scheduleService) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> GetDay([FromQuery, BindRequired] DateOnly date, CancellationToken cancellationToken)
    {
        var result = await scheduleService.GetDayAsync(date, cancellationToken);
        return result.ToHttpResult();
    }
}
