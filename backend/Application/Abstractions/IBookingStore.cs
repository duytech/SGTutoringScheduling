using TutoringScheduling.Domain;

namespace TutoringScheduling.Application.Abstractions;

/// <summary>
/// Read access to bookings. Infrastructure supplies the EF Core implementation;
/// the application never sees a <c>DbContext</c>. Methods return fully
/// materialised domain objects — no <c>IQueryable</c> leaks across the boundary.
/// </summary>
public interface IBookingStore
{
    /// <summary>The booking and its tutor, or null if no booking has that id.</summary>
    Task<Booking?> FindBookingAsync(string bookingId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Bookings on <paramref name="date"/>, tutor included. <paramref name="isActive"/>:
    /// true = only bookings still holding their slot (not cancelled), false = all bookings.
    /// </summary>
    Task<IReadOnlyList<Booking>> GetBookingsByDateAsync(
        DateOnly date, bool isActive, CancellationToken cancellationToken = default);

    /// <summary>Bookings whose date falls within the (inclusive, open-ended) range.</summary>
    Task<IReadOnlyList<Booking>> GetBookingsInRangeAsync(
        DateOnly? from, DateOnly? to, CancellationToken cancellationToken = default);
}
