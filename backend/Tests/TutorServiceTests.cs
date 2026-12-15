using TutoringScheduling.Domain;
using TutoringScheduling.Application;
using TutoringScheduling.Tests.Support;

namespace TutoringScheduling.Tests;

public class TutorServiceTests : SqlServerFixture
{
    private ITutorService Service => NewTutorService();

    [Fact]
    public async Task GetLoadsForDayAsync_WithNoBookings_ReturnsEmptyLoadsForThatDate()
    {
        var result = await Service.GetLoadsForDayAsync(new DateOnly(2026, 3, 6));
        var loads = result.Value!;

        Assert.Equal(new DateOnly(2026, 3, 6), loads.Date);
        Assert.Empty(loads.TutorLoads);
    }

    [Fact]
    public async Task GetLoadsForDayAsync_CountsBookedBookingsAndReportsTheLimit()
    {
        Add(
            BookingFactory.Create("A", start: "08:00", roomId: "R1"),
            BookingFactory.Create("B", start: "10:00", roomId: "R2"));

        var result = await Service.GetLoadsForDayAsync(new DateOnly(2026, 3, 6));
        var load = Assert.Single(result.Value!.TutorLoads);

        Assert.Equal("T1", load.TutorId);
        Assert.Equal(2, load.BookingCount);
        Assert.Equal(BookingLimits.MaxBookingsPerTutorPerDay, load.Limit);
        Assert.False(load.OverLimit);
    }

    [Fact]
    public async Task GetLoadsForDayAsync_FlagsATutorOverTheDailyLimit()
    {
        Add(Enumerable.Range(1, 7)
            .Select(hour => BookingFactory.Create(
                $"L{hour}", start: $"{7 + hour:00}:00", roomId: $"R{(hour % 6) + 1}"))
            .ToArray());

        var result = await Service.GetLoadsForDayAsync(new DateOnly(2026, 3, 6));
        var load = Assert.Single(result.Value!.TutorLoads);

        Assert.Equal(7, load.BookingCount);
        Assert.True(load.OverLimit);
    }

    [Fact]
    public async Task GetLoadsForDayAsync_IgnoresCancelledBookings()
    {
        Add(
            BookingFactory.Create("A", start: "08:00", roomId: "R1"),
            BookingFactory.Create("B", start: "10:00", roomId: "R2", status: BookingStatus.Cancelled));

        var result = await Service.GetLoadsForDayAsync(new DateOnly(2026, 3, 6));
        var load = Assert.Single(result.Value!.TutorLoads);

        Assert.Equal(1, load.BookingCount);
    }
}
