using TutoringScheduling.Application;
using TutoringScheduling.Tests.Support;

namespace TutoringScheduling.Tests;

public class RoomServiceTests : SqlServerFixture
{
    private IRoomService Service => NewRoomService();

    [Fact]
    public async Task GetRoomsAsync_ReturnsAllSixRoomsOrderedById()
    {
        var result = await Service.GetRoomsAsync();
        var rooms = result.Data!.Rooms;

        Assert.True(result.IsSuccess);
        Assert.Equal(["R1", "R2", "R3", "R4", "R5", "R6"], rooms.Select(room => room.RoomId));
        Assert.Equal("Room 1", rooms[0].RoomName);
    }
}
