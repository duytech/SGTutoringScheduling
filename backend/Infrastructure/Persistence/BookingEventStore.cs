using Microsoft.EntityFrameworkCore;
using TutoringScheduling.Application.Abstractions;
using TutoringScheduling.Domain;

namespace TutoringScheduling.Infrastructure.Persistence;

/// <summary>
/// EF Core implementation of <see cref="IBookingEventStore"/>. One of the few
/// places a <see cref="AppDbContext"/> is touched on the read path.
/// </summary>
public sealed class BookingEventStore : IBookingEventStore
{
    private readonly AppDbContext _db;

    public BookingEventStore(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<BookingEvent>> GetBookingEventsAsync(
        string bookingId, CancellationToken cancellationToken = default)
    {
        return await _db.BookingEvents
            .Where(bookingEvent => bookingEvent.BookingId == bookingId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BookingEvent>> GetCutoffMovesTouchingDayAsync(
        DateOnly date, CancellationToken cancellationToken = default)
    {
        return await _db.BookingEvents
            .Where(bookingEvent => bookingEvent.Type == BookingEventType.Moved && bookingEvent.AfterCutoff)
            .Where(bookingEvent => bookingEvent.ToDate == date || bookingEvent.FromDate == date)
            .ToListAsync(cancellationToken);
    }
}
