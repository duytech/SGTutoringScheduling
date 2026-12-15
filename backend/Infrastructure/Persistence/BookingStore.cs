using Microsoft.EntityFrameworkCore;
using TutoringScheduling.Application.Abstractions;
using TutoringScheduling.Domain;

namespace TutoringScheduling.Infrastructure.Persistence;

/// <summary>
/// EF Core implementation of <see cref="IBookingStore"/>. One of the few places
/// a <see cref="AppDbContext"/> is touched on the read path.
/// </summary>
public sealed class BookingStore : IBookingStore
{
    private readonly AppDbContext _db;

    public BookingStore(AppDbContext db)
    {
        _db = db;
    }

    public Task<Booking?> FindBookingAsync(string bookingId, CancellationToken cancellationToken = default)
    {
        return _db.Bookings
            .Include(booking => booking.Tutor)
            .FirstOrDefaultAsync(booking => booking.Id == bookingId, cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetBookingsByDateAsync(
        DateOnly date, bool isActive, CancellationToken cancellationToken = default)
    {
        var query = _db.Bookings
            .Include(booking => booking.Tutor)
            .Where(booking => booking.BookingDate == date);

        if (isActive)
        {
            query = query.Where(booking => booking.Status != BookingStatus.Cancelled);
        }

        return await SqlErrorTranslator.TranslateAsync(() => query.ToListAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<Booking>> GetBookingsInRangeAsync(
        DateOnly? from, DateOnly? to, CancellationToken cancellationToken = default)
    {
        var query = _db.Bookings.Include(booking => booking.Tutor).AsQueryable();

        if (from is { } fromDate)
        {
            query = query.Where(booking => booking.BookingDate >= fromDate);
        }

        if (to is { } toDate)
        {
            query = query.Where(booking => booking.BookingDate <= toDate);
        }

        return await query.ToListAsync(cancellationToken);
    }
}
