namespace TutoringScheduling.Domain;

public enum BookingEventType
{
    Created,
    Moved,
}

/// <summary>
/// An append-only record of something that happened to a booking. The
/// <see cref="Booking"/> row holds the current state; the events hold the
/// history, so a move never silently overwrites what a tutor was told.
/// </summary>
public sealed class BookingEvent
{
    public int Id { get; set; }

    public string BookingId { get; set; } = null!;

    public BookingEventType Type { get; set; }

    public DateTimeOffset OccurredAt { get; set; }

    // Set for a Moved event; null otherwise.
    public DateOnly? FromDate { get; set; }

    public TimeOnly? FromStartTime { get; set; }

    public string? FromRoomId { get; set; }

    public DateOnly? ToDate { get; set; }

    public TimeOnly? ToStartTime { get; set; }

    public string? ToRoomId { get; set; }

    public string? Reason { get; set; }

    /// <summary>
    /// True when the change was made after 16:00 the day before the booking —
    /// past the point where the tutor has already been told the schedule, so
    /// it must be shown as a change rather than applied silently.
    /// </summary>
    public bool AfterCutoff { get; set; }

    public Booking Booking { get; set; } = null!;
}
