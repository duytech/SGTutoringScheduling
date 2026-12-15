using TutoringScheduling.Domain;

namespace TutoringScheduling.Application.Abstractions;

/// <summary>
/// Read access to the append-only booking event log. Infrastructure supplies the
/// EF Core implementation; the application never sees a <c>DbContext</c>.
/// </summary>
public interface IBookingEventStore
{
    /// <summary>Every event recorded against a booking, in no particular order.</summary>
    Task<IReadOnlyList<BookingEvent>> GetBookingEventsAsync(
        string bookingId, CancellationToken cancellationToken = default);

    /// <summary>
    /// <see cref="BookingEventType.Moved"/> events made past the day-before cut-off
    /// that either left <paramref name="date"/> or landed on it.
    /// </summary>
    Task<IReadOnlyList<BookingEvent>> GetCutoffMovesTouchingDayAsync(
        DateOnly date, CancellationToken cancellationToken = default);
}
