using Microsoft.EntityFrameworkCore;
using TutoringScheduling.Application.Abstractions;
using TutoringScheduling.Domain;

namespace TutoringScheduling.Infrastructure.Persistence;

/// <summary>
/// EF Core implementation of <see cref="IMoveRecorder"/>. The only place a
/// <see cref="AppDbContext"/> is touched on the write path.
/// </summary>
public sealed class MoveRecorder : IMoveRecorder
{
    private readonly AppDbContext _db;

    public MoveRecorder(AppDbContext db)
    {
        _db = db;
    }

    public async Task RecordMoveAsync(Booking movedBooking, BookingEvent moveEvent, CancellationToken cToken = default)
    {
        _db.Bookings.Update(movedBooking);
        _db.BookingEvents.Add(moveEvent);

        try
        {
            await SqlErrorTranslator.TranslateAsync(() => _db.SaveChangesAsync(cToken));
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrentWriteConflictException("The booking was changed by another request at the same time.", ex);
        }
    }
}
