using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TutoringScheduling.Domain;

namespace TutoringScheduling.Infrastructure.Persistence;

/// <summary>
/// Loads the centre's schedule from the seed export the first time the
/// database is empty. The export is treated as historical truth: rows that
/// break current booking rules are inserted exactly as they are.
/// </summary>
public static class DbSeeder
{
    private const int RoomCount = 6;

    // The export has no creation timestamps; each booking is assumed to have
    // been made this many days ahead, well before any cut-off.
    private const int AssumedBookingLeadDays = 7;

    // Column positions in tutors.csv.
    private const int TutorIdColumn = 0;
    private const int TutorNameColumn = 1;
    private const int TutorSubjectColumn = 2;
    private const int TutorPhoneColumn = 3;

    // Column positions in lessons_export.csv.
    private const int BookingIdColumn = 0;
    private const int BookingDateColumn = 1;
    private const int BookingStartTimeColumn = 2;
    private const int BookingDurationColumn = 3;
    private const int BookingStudentColumn = 4;
    private const int BookingTutorColumn = 5;
    private const int BookingRoomColumn = 6;
    private const int BookingStatusColumn = 7;
    private const int BookingCancelledAtColumn = 8;
    private const int BookingNoteColumn = 9;

    /// <summary>
    /// Bookings that share a tutor, room and slot on purpose ("exam pair -
    /// half price"). The seed CSV has no group column, so the pairing is
    /// applied here from a known id set rather than inferred from the note
    /// text. See brief-notes.md, "Real conflicts found in seed data".
    /// </summary>
    private static readonly Dictionary<string, string> ExamPairGroupByBookingId = new()
    {
        ["L009"] = "G1",
        ["L010"] = "G1",
    };

    public static async Task SeedAsync(AppDbContext db, string seedRootPath, CancellationToken cToken = default)
    {
        var alreadySeeded = await db.Bookings.AnyAsync(cToken);

        if (alreadySeeded)
        {
            return;
        }

        var seedDirectory = Path.Combine(seedRootPath, "seed-data");

        var rooms = BuildRooms();
        var tutors = ReadTutors(Path.Combine(seedDirectory, "tutors.csv"));
        var bookings = ReadBookings(Path.Combine(seedDirectory, "lessons_export.csv"));

        db.Rooms.AddRange(rooms);
        db.Tutors.AddRange(tutors);
        db.Bookings.AddRange(bookings);
        db.BookingEvents.AddRange(BuildHistory(bookings));

        await db.SaveChangesAsync(cToken);
    }

    private static IEnumerable<BookingEvent> BuildHistory(IReadOnlyList<Booking> bookings)
    {
        foreach (var booking in bookings)
        {
            yield return new BookingEvent
            {
                BookingId = booking.Id,
                Type = BookingEventType.Created,
                OccurredAt = new DateTimeOffset(
                    booking.BookingDate.AddDays(-AssumedBookingLeadDays),
                    new TimeOnly(12, 0),
                    CentreCalendar.TimeZoneOffset),
            };
        }

        // L032's note says it was moved from Sunday, but the export keeps no
        // record of the original booking. Reconstruct that as an event so the
        // history is not lost -- this is the gap the feature closes.
        var movedFromSunday = bookings.FirstOrDefault(booking => booking.Id == "L032");
        if (movedFromSunday is not null)
        {
            yield return new BookingEvent
            {
                BookingId = movedFromSunday.Id,
                Type = BookingEventType.Moved,
                OccurredAt = new DateTimeOffset(
                    new DateOnly(2026, 3, 4), new TimeOnly(14, 0), CentreCalendar.TimeZoneOffset),
                FromDate = new DateOnly(2026, 3, 8),
                FromStartTime = movedFromSunday.StartTime,
                FromRoomId = movedFromSunday.RoomId,
                ToDate = movedFromSunday.BookingDate,
                ToStartTime = movedFromSunday.StartTime,
                ToRoomId = movedFromSunday.RoomId,
                Reason = "moved from Sunday at the family's request",
                AfterCutoff = false,
            };
        }
    }

    private static List<Room> BuildRooms()
    {
        return Enumerable.Range(1, RoomCount)
            .Select(number => new Room { Id = $"R{number}", Name = $"Room {number}" })
            .ToList();
    }

    internal static List<Tutor> ReadTutors(string filePath)
    {
        return ReadDataRows(filePath)
            .Select(fields => new Tutor
            {
                Id = fields[TutorIdColumn],
                Name = fields[TutorNameColumn],
                Subject = fields[TutorSubjectColumn],
                Phone = fields[TutorPhoneColumn],
            })
            .ToList();
    }

    internal static List<Booking> ReadBookings(string filePath)
    {
        var bookings = new List<Booking>();

        foreach (var fields in ReadDataRows(filePath))
        {
            var id = fields[BookingIdColumn];
            var cancelledAtRaw = fields[BookingCancelledAtColumn];
            var note = fields[BookingNoteColumn];

            bookings.Add(new Booking
            {
                Id = id,
                BookingDate = DateOnly.ParseExact(fields[BookingDateColumn], "yyyy-MM-dd", CultureInfo.InvariantCulture),
                StartTime = TimeOnly.ParseExact(fields[BookingStartTimeColumn], "HH:mm", CultureInfo.InvariantCulture),
                DurationMinutes = int.Parse(fields[BookingDurationColumn], CultureInfo.InvariantCulture),
                StudentName = fields[BookingStudentColumn],
                TutorId = fields[BookingTutorColumn],
                RoomId = fields[BookingRoomColumn],
                Status = ParseStatus(fields[BookingStatusColumn]),
                CancelledAt = string.IsNullOrWhiteSpace(cancelledAtRaw)
                    ? null
                    : DateTimeOffset.Parse(cancelledAtRaw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                Note = string.IsNullOrWhiteSpace(note) ? null : note,
                GroupId = ExamPairGroupByBookingId.GetValueOrDefault(id),
            });
        }

        return bookings;
    }

    private static BookingStatus ParseStatus(string raw) => raw.Trim().ToLowerInvariant() switch
    {
        "booked" => BookingStatus.Booked,
        "cancelled" => BookingStatus.Cancelled,
        "no_show" => BookingStatus.NoShow,
        _ => throw new FormatException($"Unknown booking status '{raw}' in seed data."),
    };

    /// <summary>
    /// Yields the data rows of a simple comma-separated export (header skipped).
    /// The seed files have no quoted fields or embedded commas; only the final
    /// column may contain other punctuation, so the split is capped at the
    /// known column count.
    /// </summary>
    private static IEnumerable<string[]> ReadDataRows(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
        {
            yield break;
        }

        var columnCount = lines[0].Split(',').Length;

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            yield return line.Split(',', columnCount);
        }
    }
}
