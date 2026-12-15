namespace TutoringScheduling.Application.Contracts;

public sealed class ScheduleDayResponse
{
    public bool IsMonday { get; set; }

    public List<RoomScheduleDto> Rooms { get; set; } = [];

    /// <summary>
    /// Moves touching this day that were made after 16:00 the day before — the
    /// changes a tutor needs to be told about rather than discover.
    /// </summary>
    public List<BookingEventDto> Changes { get; set; } = [];
}

public sealed class RoomScheduleDto
{
    public required string RoomId { get; set; }

    public required string RoomName { get; set; }

    public List<BookingDto> Bookings { get; set; } = [];
}
