namespace TutoringScheduling.Application.Contracts;

public sealed class RoomsResponse
{
    public List<RoomDto> Rooms { get; set; } = [];
}

public sealed class RoomDto
{
    public required string RoomId { get; set; }

    public required string RoomName { get; set; }
}
