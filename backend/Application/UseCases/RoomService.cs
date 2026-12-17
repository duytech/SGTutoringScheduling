using TutoringScheduling.Application.Abstractions;
using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Application;

/// <summary>
/// Lists the centre's rooms. Read-only: the brief fixes the centre at six rooms.
/// </summary>
public sealed class RoomService : IRoomService
{
    private readonly IRoomStore _rooms;

    public RoomService(IRoomStore rooms)
    {
        _rooms = rooms;
    }

    public async Task<Result<RoomsResponse>> GetRoomsAsync(CancellationToken cToken = default)
    {
        var rooms = await _rooms.GetRoomsAsync(cToken);

        return Result.Success(new RoomsResponse
        {
            Rooms = rooms
                .Select(room => new RoomDto
                {
                    RoomId = room.Id,
                    RoomName = room.Name,
                })
                .ToList(),
        });
    }
}
