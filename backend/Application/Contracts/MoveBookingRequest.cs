namespace TutoringScheduling.Application.Contracts;

public sealed class MoveBookingRequest
{
    public DateOnly ToDate { get; set; }

    public TimeOnly ToStartTime { get; set; }

    /// <summary>Optional: keep the current room when omitted.</summary>
    public string? ToRoomId { get; set; }

    public string? Reason { get; set; }
}

public sealed class MoveBookingResponse
{
    public required BookingDto Booking { get; set; }

    public required BookingEventDto Event { get; set; }

    /// <summary>Non-blocking conflicts the move still leaves in place (e.g. tutor over daily limit).</summary>
    public List<BookingConflictDto> Warnings { get; set; } = [];
}

public sealed class MoveRejectedResponse
{
    public required string Reason { get; set; }

    public List<BookingConflictDto> Conflicts { get; set; } = [];
}
