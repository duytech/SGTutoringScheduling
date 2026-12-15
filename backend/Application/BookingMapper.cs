using TutoringScheduling.Application.Contracts;
using TutoringScheduling.Domain;

namespace TutoringScheduling.Application;

public static class BookingMapper
{
    public static BookingDto ToDto(
        Booking booking,
        IReadOnlyList<string>? conflictCodes = null,
        bool movedAfterCutoff = false)
    {
        return new BookingDto
        {
            Id = booking.Id,
            Date = booking.BookingDate,
            StartTime = booking.StartTime,
            EndTime = booking.StartTime.AddMinutes(booking.DurationMinutes),
            DurationMinutes = booking.DurationMinutes,
            StudentName = booking.StudentName,
            TutorId = booking.TutorId,
            TutorName = booking.Tutor.Name,
            RoomId = booking.RoomId,
            Status = booking.Status.ToString(),
            GroupId = booking.GroupId,
            MovedAfterCutoff = movedAfterCutoff,
            ConflictCodes = conflictCodes is null ? [] : [.. conflictCodes],
        };
    }

    public static BookingEventDto ToDto(BookingEvent bookingEvent)
    {
        return new BookingEventDto
        {
            BookingId = bookingEvent.BookingId,
            Type = bookingEvent.Type.ToString(),
            OccurredAt = bookingEvent.OccurredAt,
            FromDate = bookingEvent.FromDate,
            FromStartTime = bookingEvent.FromStartTime,
            FromRoomId = bookingEvent.FromRoomId,
            ToDate = bookingEvent.ToDate,
            ToStartTime = bookingEvent.ToStartTime,
            ToRoomId = bookingEvent.ToRoomId,
            Reason = bookingEvent.Reason,
            AfterCutoff = bookingEvent.AfterCutoff,
        };
    }
}
