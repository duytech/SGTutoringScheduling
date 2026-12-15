using TutoringScheduling.Application.Contracts;
using TutoringScheduling.Application;
using TutoringScheduling.Tests.Support;

namespace TutoringScheduling.Tests;

public class ScheduleServiceTests : SqlServerFixture
{
    private IScheduleService Service => NewScheduleService();

    [Fact]
    public async Task GetDayAsync_ReturnsEveryRoom_EvenWhenEmpty()
    {
        var result = await Service.GetDayAsync(new DateOnly(2026, 3, 6));
        var day = result.Value!;

        Assert.Equal(6, day.Rooms.Count);
        Assert.All(day.Rooms, room => Assert.Empty(room.Bookings));
        Assert.False(day.IsMonday);
    }

    [Fact]
    public async Task GetDayAsync_TagsEachBookingInvolvedInAClash()
    {
        // Same tutor, two rooms, same slot -> tutor double booked.
        Add(
            BookingFactory.Create("A", roomId: "R1", student: "Chau"),
            BookingFactory.Create("B", roomId: "R2", student: "Long"));

        var result = await Service.GetDayAsync(new DateOnly(2026, 3, 6));
        var day = result.Value!;

        var bookings = day.Rooms.SelectMany(room => room.Bookings).ToList();
        Assert.Equal(2, bookings.Count);
        Assert.All(bookings, booking =>
            Assert.Contains(ConflictCodes.TutorDoubleBooked, booking.ConflictCodes));
    }

    [Fact]
    public async Task GetDayAsync_ListsMovesMadeAfterTheCutoffAndMarksTheBooking()
    {
        Add(BookingFactory.Create("L1", date: "2026-03-06", start: "09:00", roomId: "R1"));

        await NewMover(new FixedClock("2026-03-06T09:00:00")).MoveAsync(
            "L1",
            new() { ToDate = new DateOnly(2026, 3, 6), ToStartTime = new TimeOnly(11, 0) });

        var result = await Service.GetDayAsync(new DateOnly(2026, 3, 6));
        var day = result.Value!;

        Assert.Single(day.Changes, change => change.BookingId == "L1");
        var booking = day.Rooms.SelectMany(room => room.Bookings).Single();
        Assert.True(booking.MovedAfterCutoff);
    }

    [Fact]
    public async Task GetConflictsAsync_RespectsDateRange()
    {
        Add(BookingFactory.Create("M", date: "2026-03-09", start: "10:00"));

        var beforeMonday = await Service.GetConflictsAsync(new DateOnly(2026, 3, 6), new DateOnly(2026, 3, 8));
        var onMonday = await Service.GetConflictsAsync(new DateOnly(2026, 3, 9), new DateOnly(2026, 3, 9));

        Assert.Empty(beforeMonday.Value!.Conflicts);
        Assert.Single(onMonday.Value!.Conflicts);
    }
}
