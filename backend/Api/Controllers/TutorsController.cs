using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TutoringScheduling.Api.Extensions;
using TutoringScheduling.Application;

namespace TutoringScheduling.Api.Controllers;

[ApiController]
[Route("api/tutors")]
public sealed class TutorsController(ITutorService tutorService) : ControllerBase
{
    [HttpGet("loads")]
    public async Task<IResult> GetLoads([FromQuery, BindRequired] DateOnly date, CancellationToken cancellationToken)
    {
        var result = await tutorService.GetLoadsForDayAsync(date, cancellationToken);
        return result.ToHttpResult();
    }
}
