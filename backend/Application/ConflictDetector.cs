using TutoringScheduling.Application.Contracts;
using TutoringScheduling.Domain;

namespace TutoringScheduling.Application;

/// <summary>
/// Scans a set of bookings and reports every clash. Pure function, no data
/// access: the caller decides which slice of the schedule to feed in.
///
/// Cancelled bookings are ignored (they free the slot). No-shows are kept
/// (they do not). Two bookings that share a <see cref="Booking.GroupId"/> are
/// a sanctioned exam pair and never clash with each other.
/// </summary>
public static class ConflictDetector
{
    public static IReadOnlyList<BookingConflictDto> Detect(IReadOnlyList<Booking> bookings)
    {
        var active = bookings
            .Where(booking => booking.Status != BookingStatus.Cancelled)
            .ToList();

        var conflicts = new List<BookingConflictDto>();
        conflicts.AddRange(FindOverlapConflicts(active));
        conflicts.AddRange(FindDailyLimitConflicts(active));
        conflicts.AddRange(FindMondayConflicts(active));

        return conflicts
            .OrderByDescending(conflict => conflict.Severity == ConflictSeverities.Error)
            .ThenBy(conflict => conflict.Date)
            .ThenBy(conflict => conflict.Code, StringComparer.Ordinal)
            .ThenBy(conflict => string.Join(',', conflict.BookingIds), StringComparer.Ordinal)
            .ToList();
    }

    private static IEnumerable<BookingConflictDto> FindOverlapConflicts(IReadOnlyList<Booking> active)
    {
        for (var i = 0; i < active.Count; i++)
        {
            for (var j = i + 1; j < active.Count; j++)
            {
                var first = active[i];
                var second = active[j];

                if (!Overlaps(first, second))
                {
                    continue;
                }

                if (IsSameExamPair(first, second))
                {
                    continue;
                }

                foreach (var conflict in FindPairConflicts(first, second))
                {
                    yield return conflict;
                }
            }
        }
    }

    // The tutor, room and student clashes between two overlapping bookings.
    private static IEnumerable<BookingConflictDto> FindPairConflicts(Booking first, Booking second)
    {
        var when = $"{first.BookingDate:yyyy-MM-dd} {Earliest(first, second):HH\\:mm}";

        if (first.TutorId == second.TutorId)
        {
            yield return ToBookingConflict(
                ConflictCodes.TutorDoubleBooked,
                first, second,
                $"Tutor '{TutorLabel(first)}' is booked for two overlapping bookings on {when}.",
                tutorId: first.TutorId);
        }

        if (first.RoomId == second.RoomId)
        {
            yield return ToBookingConflict(
                ConflictCodes.RoomDoubleBooked,
                first, second,
                $"Room '{first.RoomId}' holds two overlapping bookings on {when}.",
                roomId: first.RoomId);
        }

        if (string.Equals(first.StudentName, second.StudentName, StringComparison.OrdinalIgnoreCase))
        {
            yield return ToBookingConflict(
                ConflictCodes.StudentDoubleBooked,
                first, second,
                $"Student '{first.StudentName}' is booked for two overlapping bookings on {when}.",
                studentName: first.StudentName);
        }
    }

    private static IEnumerable<BookingConflictDto> FindDailyLimitConflicts(IReadOnlyList<Booking> active)
    {
        return active
            .GroupBy(booking => (booking.TutorId, booking.BookingDate))
            .Where(group => group.Count() > BookingLimits.MaxBookingsPerTutorPerDay)
            .Select(group => new BookingConflictDto
            {
                Code = ConflictCodes.TutorDailyLimit,
                Severity = ConflictSeverities.Warning,
                Date = group.Key.BookingDate,
                Message =
                    $"Tutor '{TutorLabel(group.First())}' has {group.Count()} bookings on " +
                    $"{group.Key.BookingDate:yyyy-MM-dd}, over the daily limit of " +
                    $"{BookingLimits.MaxBookingsPerTutorPerDay}.",
                BookingIds = OrderedIds(group),
                TutorId = group.Key.TutorId,
            });
    }

    private static IEnumerable<BookingConflictDto> FindMondayConflicts(IReadOnlyList<Booking> active)
    {
        return active
            .Where(booking => booking.BookingDate.DayOfWeek == DayOfWeek.Monday)
            .GroupBy(booking => booking.BookingDate)
            .Select(group => new BookingConflictDto
            {
                Code = ConflictCodes.CentreClosedMonday,
                Severity = ConflictSeverities.Warning,
                Date = group.Key,
                Message =
                    $"{group.Count()} booking(s) are scheduled on Monday " +
                    $"{group.Key:yyyy-MM-dd}, when the centre is closed to bookings.",
                BookingIds = OrderedIds(group),
            });
    }

    private static bool Overlaps(Booking first, Booking second)
    {
        return first.BookingDate == second.BookingDate
            && first.GetStartDateTime() < second.GetEndDateTime()
            && second.GetStartDateTime() < first.GetEndDateTime();
    }

    private static bool IsSameExamPair(Booking first, Booking second)
    {
        return first.GroupId is not null && first.GroupId == second.GroupId;
    }

    // Falls back to the ID when the Tutor navigation is not loaded (CSV seed reader, unit tests).
    private static string TutorLabel(Booking booking)
    {
        return booking.Tutor?.Name ?? booking.TutorId;
    }

    private static TimeOnly Earliest(Booking first, Booking second)
    {
        return first.StartTime <= second.StartTime ? first.StartTime : second.StartTime;
    }

    private static BookingConflictDto ToBookingConflict(
        string code,
        Booking first,
        Booking second,
        string message,
        string? tutorId = null,
        string? roomId = null,
        string? studentName = null)
    {
        return new BookingConflictDto
        {
            Code = code,
            Severity = ConflictSeverities.Error,
            Date = first.BookingDate,
            Message = message,
            BookingIds = new[] { first.Id, second.Id }.OrderBy(id => id, StringComparer.Ordinal).ToList(),
            TutorId = tutorId,
            RoomId = roomId,
            StudentName = studentName,
        };
    }

    private static List<string> OrderedIds(IEnumerable<Booking> bookings)
    {
        return bookings
            .OrderBy(booking => booking.StartTime)
            .ThenBy(booking => booking.Id, StringComparer.Ordinal)
            .Select(booking => booking.Id)
            .ToList();
    }
}
