using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TutoringScheduling.Application;
using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Api.Controllers;

[ApiController]
[Route("api/tutors")]
public sealed class TutorsController(ITutorService tutorService) : ControllerBase
{
    [HttpGet("loads")]
    public Task<Result<TutorLoadsResponse>> GetLoads([FromQuery, BindRequired] DateOnly date, CancellationToken cToken)
        => tutorService.GetLoadsForDayAsync(date, cToken);
}
