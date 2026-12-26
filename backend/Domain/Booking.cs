namespace TutoringScheduling.Domain;

public sealed class Booking
{
    public string Id { get; set; } = null!;

    public string StudentName { get; set; } = null!;

    public DateOnly BookingDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public int DurationMinutes { get; set; }

    public string TutorId { get; set; } = null!;

    public string RoomId { get; set; } = null!;

    public BookingStatus Status { get; set; }

    /// <summary>
    /// Links bookings that share a tutor, room and slot on purpose (exam pairs).
    /// Null for an ordinary booking. Set only by an explicit pairing action,
    /// never inferred from a coincidental duplicate.
    /// </summary>
    public string? GroupId { get; set; }

    public DateTimeOffset? CancelledAt { get; set; }

    public string? Note { get; set; }

    /// <summary>Set by the database on every write, so a write based on an outdated read is refused.</summary>
    public byte[] RowVersion { get; set; } = null!;

    public Tutor Tutor { get; set; } = null!;

    public Room Room { get; set; } = null!;

    public DateTime GetStartDateTime()
    {
        return BookingDate.ToDateTime(StartTime);
    }

    public DateTime GetEndDateTime()
    {
        return GetStartDateTime().AddMinutes(DurationMinutes);
    }
}
