using TutoringScheduling.Application.Abstractions;
using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Application;

/// <inheritdoc cref="IScheduleService"/>
public sealed class ScheduleService : IScheduleService
{
    private readonly IBookingStore _bookings;
    private readonly IRoomStore _rooms;
    private readonly IBookingEventStore _events;

    public ScheduleService(IBookingStore bookings, IRoomStore rooms, IBookingEventStore events)
    {
        _bookings = bookings;
        _rooms = rooms;
        _events = events;
    }

    public async Task<Result<ScheduleDayResponse>> GetDayAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var rooms = await _rooms.GetRoomsAsync(cancellationToken);
        var bookings = await _bookings.GetBookingsByDateAsync(date, isActive: false, cancellationToken);

        // The detector still runs, but only to tag each booking with its conflict
        // codes. The day's conflict list is its own read view: GET /api/conflicts.
        var conflicts = ConflictDetector.Detect(bookings);
        var codesByBookingId = MapConflictCodesByBooking(conflicts);

        var cutoffMoves = await _events.GetCutoffMovesTouchingDayAsync(date, cancellationToken);

        var landedLate = cutoffMoves
            .Where(bookingEvent => bookingEvent.ToDate == date)
            .Select(bookingEvent => bookingEvent.BookingId)
            .ToHashSet();

        var roomSchedules = rooms
            .Select(room => new RoomScheduleDto
            {
                RoomId = room.Id,
                RoomName = room.Name,
                Bookings = bookings
                    .Where(booking => booking.RoomId == room.Id)
                    .OrderBy(booking => booking.StartTime)
                    .ThenBy(booking => booking.Id, StringComparer.Ordinal)
                    .Select(booking => BookingMapper.ToDto(
                        booking,
                        codesByBookingId.GetValueOrDefault(booking.Id),
                        movedAfterCutoff: landedLate.Contains(booking.Id)))
                    .ToList(),
            })
            .ToList();

        return Result.Success(new ScheduleDayResponse
        {
            IsMonday = date.DayOfWeek == DayOfWeek.Monday,
            Rooms = roomSchedules,
            Changes = cutoffMoves
                .OrderBy(bookingEvent => bookingEvent.OccurredAt)
                .Select(BookingMapper.ToDto)
                .ToList(),
        });
    }

    public async Task<Result<BookingHistoryResponse>> GetBookingHistoryAsync(
        string bookingId,
        CancellationToken cancellationToken = default)
    {
        var booking = await _bookings.FindBookingAsync(bookingId, cancellationToken);

        if (booking is null)
        {
            return Result.Failure<BookingHistoryResponse>(
                new Error(ErrorCodes.BookingNotFound, $"Booking '{bookingId}' not found."));
        }

        // SQLite cannot sort by DateTimeOffset, so order once materialised.
        var events = await _events.GetBookingEventsAsync(bookingId, cancellationToken);

        return Result.Success(new BookingHistoryResponse
        {
            Booking = BookingMapper.ToDto(booking),
            Events = events
                .OrderBy(bookingEvent => bookingEvent.OccurredAt)
                .ThenBy(bookingEvent => bookingEvent.Id)
                .Select(BookingMapper.ToDto)
                .ToList(),
        });
    }

    public async Task<Result<ConflictsResponse>> GetConflictsAsync(
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken = default)
    {
        var bookings = await _bookings.GetBookingsInRangeAsync(from, to, cancellationToken);
        var conflicts = ConflictDetector.Detect(bookings);

        return Result.Success(new ConflictsResponse
        {
            From = from,
            To = to,
            Summary = new ConflictSummary
            {
                Errors = conflicts.Count(c => c.Severity == ConflictSeverities.Error),
                Warnings = conflicts.Count(c => c.Severity == ConflictSeverities.Warning),
            },
            Conflicts = conflicts.ToList(),
        });
    }

    private static Dictionary<string, List<string>> MapConflictCodesByBooking(
        IReadOnlyList<BookingConflictDto> conflicts)
    {
        var codesByBookingId = new Dictionary<string, List<string>>();

        foreach (var conflict in conflicts)
        {
            foreach (var bookingId in conflict.BookingIds)
            {
                if (!codesByBookingId.TryGetValue(bookingId, out var codes))
                {
                    codes = [];
                    codesByBookingId[bookingId] = codes;
                }

                if (!codes.Contains(conflict.Code))
                {
                    codes.Add(conflict.Code);
                }
            }
        }

        return codesByBookingId;
    }
}
