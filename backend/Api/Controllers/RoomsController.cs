using Microsoft.AspNetCore.Mvc;
using TutoringScheduling.Application;
using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController(IRoomService roomService) : ControllerBase
{
    [HttpGet]
    public Task<Result<RoomsResponse>> GetRooms(CancellationToken cToken)
        => roomService.GetRoomsAsync(cToken);
}
