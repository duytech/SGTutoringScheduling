using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TutoringScheduling.Application;
using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Api.Controllers;

[ApiController]
[Route("api/schedule")]
public sealed class ScheduleController(IScheduleService scheduleService) : ControllerBase
{
    [HttpGet]
    public Task<Result<ScheduleDayResponse>> GetDay([FromQuery, BindRequired] DateOnly date, CancellationToken cToken)
        => scheduleService.GetDayAsync(date, cToken);
}
