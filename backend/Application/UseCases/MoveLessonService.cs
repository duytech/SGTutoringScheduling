using TutoringScheduling.Application.Abstractions;
using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;
using TutoringScheduling.Domain;

namespace TutoringScheduling.Application;

/// <inheritdoc cref="IMoveLessonService"/>
public sealed class MoveLessonService : IMoveLessonService
{
    private readonly IBookingStore _bookings;
    private readonly IRoomStore _rooms;
    private readonly IMoveRecorder _moves;
    private readonly IClock _clock;
    private readonly IUnitOfWork _unitOfWork;

    public MoveLessonService(
        IBookingStore bookings, IRoomStore rooms, IMoveRecorder moves, IClock clock, IUnitOfWork unitOfWork)
    {
        _bookings = bookings;
        _rooms = rooms;
        _moves = moves;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<MoveLessonResponse>> MoveAsync(
        string bookingId,
        MoveLessonRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.ToDate == default || request.ToStartTime == default)
        {
            return Result.Failure<MoveLessonResponse>(
                new Error(ErrorCodes.MoveInvalidRequest, "toDate and toStartTime are required."));
        }

        var booking = await _bookings.FindBookingAsync(bookingId, cancellationToken);

        if (booking is null)
        {
            return Result.Failure<MoveLessonResponse>(
                new Error(ErrorCodes.LessonNotFound, $"Lesson '{bookingId}' not found."));
        }

        if (booking.Status != BookingStatus.Booked)
        {
            return Result.Failure<MoveLessonResponse>(new Error(
                ErrorCodes.MoveNotBookable,
                $"Lesson {bookingId} is {booking.Status.ToString().ToLowerInvariant()} and cannot be moved."));
        }

        if (booking.GroupId is not null)
        {
            return Result.Failure<MoveLessonResponse>(new Error(
                ErrorCodes.MovePairedLesson,
                $"Lesson {bookingId} is part of exam pair '{booking.GroupId}'; the pair must be moved together (not supported)."));
        }

        var toRoomId = request.ToRoomId ?? booking.RoomId;

        var isSameSlot = request.ToDate == booking.LessonDate
            && request.ToStartTime == booking.StartTime
            && toRoomId == booking.RoomId;

        if (isSameSlot)
        {
            return Result.Failure<MoveLessonResponse>(
                new Error(ErrorCodes.MoveNoChange, "The lesson is already at that date, time and room."));
        }

        if (CentreCalendar.IsClosed(request.ToDate))
        {
            return Result.Failure<MoveLessonResponse>(new Error(
                ErrorCodes.MoveCentreClosed,
                $"The centre is closed on {request.ToDate:dddd dd MMM}; pick another day."));
        }

        var roomExists = await _rooms.RoomExistsAsync(toRoomId, cancellationToken);

        if (!roomExists)
        {
            return Result.Failure<MoveLessonResponse>(
                new Error(ErrorCodes.MoveRoomNotFound, $"Room '{toRoomId}' does not exist."));
        }

        // A Serializable transaction spans the read-check-write sequence below so
        // two concurrent moves into the same free room+slot cannot both pass the
        // conflict check and both commit (see PLAN-move-lesson-concurrency.md).
        await using var transaction = await _unitOfWork.BeginSerializableTransactionAsync(cancellationToken);

        try
        {
            var activeBookingsByDate = await _bookings.GetBookingsByDateAsync(request.ToDate, isActive: true, cancellationToken);

            var bookingsToCheck = activeBookingsByDate
                .Where(otherBooking => otherBooking.Id != bookingId)
                .ToList();

            var movedBooking = CloneInto(booking, request.ToDate, request.ToStartTime, toRoomId);
            bookingsToCheck.Add(movedBooking);

            var conflicts = ConflictDetector.Detect(bookingsToCheck)
                .Where(conflict => conflict.BookingIds.Contains(bookingId))
                .ToList();

            var blocking = conflicts.Where(c => c.Severity == ConflictSeverities.Error).ToList();
            if (blocking.Count > 0)
            {
                return Result.Failure<MoveLessonResponse>(
                    new MoveConflictError("The move would clash with another lesson.", blocking));
            }

            // Built before the booking is updated, so the From* fields still hold the original slot.
            var bookingEvent = new BookingEvent
            {
                BookingId = bookingId,
                Type = BookingEventType.Moved,
                OccurredAt = _clock.Now,
                FromDate = booking.LessonDate,
                FromStartTime = booking.StartTime,
                FromRoomId = booking.RoomId,
                ToDate = request.ToDate,
                ToStartTime = request.ToStartTime,
                ToRoomId = toRoomId,
                Reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim(),
                AfterCutoff = _clock.Now > CentreCalendar.ChangeCutoff(booking.LessonDate),
            };

            booking.LessonDate = request.ToDate;
            booking.StartTime = request.ToStartTime;
            booking.RoomId = toRoomId;

            await _moves.RecordMoveAsync(booking, bookingEvent, cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success(new MoveLessonResponse
            {
                Lesson = LessonMapper.ToDto(booking),
                Event = LessonMapper.ToDto(bookingEvent),
                Warnings = conflicts.Where(c => c.Severity == ConflictSeverities.Warning).ToList(),
            });
        }
        catch (ConcurrentWriteConflictException)
        {
            return Result.Failure<MoveLessonResponse>(new Error(
                ErrorCodes.MoveRetry,
                "The slot was taken by another request at the same time; please retry."));
        }
    }

    private static Booking CloneInto(Booking source, DateOnly date, TimeOnly start, string roomId)
    {
        return new Booking
        {
            Id = source.Id,
            StudentName = source.StudentName,
            LessonDate = date,
            StartTime = start,
            DurationMinutes = source.DurationMinutes,
            TutorId = source.TutorId,
            RoomId = roomId,
            Status = source.Status,
            GroupId = source.GroupId,
        };
    }
}
