using TutoringScheduling.Application.Abstractions;
using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;
using TutoringScheduling.Domain;

namespace TutoringScheduling.Application;

/// <inheritdoc cref="IMoveBookingService"/>
public sealed class MoveBookingService : IMoveBookingService
{
    private readonly IBookingStore _bookings;
    private readonly IRoomStore _rooms;
    private readonly IMoveRecorder _moves;
    private readonly IClock _clock;
    private readonly IUnitOfWork _unitOfWork;

    public MoveBookingService(
        IBookingStore bookings, IRoomStore rooms, IMoveRecorder moves, IClock clock, IUnitOfWork unitOfWork)
    {
        _bookings = bookings;
        _rooms = rooms;
        _moves = moves;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<MoveBookingResponse>> MoveAsync(
        string bookingId,
        MoveBookingRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.ToDate == default || request.ToStartTime == default)
        {
            return Result.Failure<MoveBookingResponse>(
                new Error(ErrorCodes.MoveInvalidRequest, "toDate and toStartTime are required."));
        }

        var booking = await _bookings.FindBookingAsync(bookingId, cancellationToken);

        if (booking is null)
        {
            return Result.Failure<MoveBookingResponse>(
                new Error(ErrorCodes.BookingNotFound, $"Booking '{bookingId}' not found."));
        }

        if (booking.Status != BookingStatus.Booked)
        {
            return Result.Failure<MoveBookingResponse>(new Error(
                ErrorCodes.MoveNotBookable,
                $"Booking {bookingId} is {booking.Status.ToString().ToLowerInvariant()} and cannot be moved."));
        }

        if (booking.GroupId is not null)
        {
            return Result.Failure<MoveBookingResponse>(new Error(
                ErrorCodes.MovePairedBooking,
                $"Booking {bookingId} is part of exam pair '{booking.GroupId}'; the pair must be moved together (not supported)."));
        }

        var toRoomId = request.ToRoomId ?? booking.RoomId;

        var isSameSlot = request.ToDate == booking.BookingDate
            && request.ToStartTime == booking.StartTime
            && toRoomId == booking.RoomId;

        if (isSameSlot)
        {
            return Result.Failure<MoveBookingResponse>(
                new Error(ErrorCodes.MoveNoChange, "The booking is already at that date, time and room."));
        }

        if (CentreCalendar.IsClosed(request.ToDate))
        {
            return Result.Failure<MoveBookingResponse>(new Error(
                ErrorCodes.MoveCentreClosed,
                $"The centre is closed on {request.ToDate:dddd dd MMM}; pick another day."));
        }

        var roomExists = await _rooms.RoomExistsAsync(toRoomId, cancellationToken);

        if (!roomExists)
        {
            return Result.Failure<MoveBookingResponse>(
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
                return Result.Failure<MoveBookingResponse>(
                    new MoveConflictError("The move would clash with another booking.", blocking));
            }

            // Built before the booking is updated, so the From* fields still hold the original slot.
            var bookingEvent = new BookingEvent
            {
                BookingId = bookingId,
                Type = BookingEventType.Moved,
                OccurredAt = _clock.Now,
                FromDate = booking.BookingDate,
                FromStartTime = booking.StartTime,
                FromRoomId = booking.RoomId,
                ToDate = request.ToDate,
                ToStartTime = request.ToStartTime,
                ToRoomId = toRoomId,
                Reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim(),
                AfterCutoff = _clock.Now > CentreCalendar.ChangeCutoff(booking.BookingDate),
            };

            booking.BookingDate = request.ToDate;
            booking.StartTime = request.ToStartTime;
            booking.RoomId = toRoomId;

            await _moves.RecordMoveAsync(booking, bookingEvent, cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success(new MoveBookingResponse
            {
                Booking = BookingMapper.ToDto(booking),
                Event = BookingMapper.ToDto(bookingEvent),
                Warnings = conflicts.Where(c => c.Severity == ConflictSeverities.Warning).ToList(),
            });
        }
        catch (ConcurrentWriteConflictException)
        {
            return Result.Failure<MoveBookingResponse>(new Error(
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
            BookingDate = date,
            StartTime = start,
            DurationMinutes = source.DurationMinutes,
            TutorId = source.TutorId,
            Tutor = source.Tutor,
            RoomId = roomId,
            Status = source.Status,
            GroupId = source.GroupId,
        };
    }
}
