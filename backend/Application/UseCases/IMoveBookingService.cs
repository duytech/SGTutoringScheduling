using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Application;

/// <summary>
/// Reschedules a single booking: checks the target slot against the one conflict
/// engine, updates the current-state row, and records the change as an event so
/// a move made after the cut-off stays visible.
/// </summary>
public interface IMoveBookingService
{
    Task<Result<MoveBookingResponse>> MoveAsync(
        string bookingId, MoveBookingRequest request, CancellationToken cancellationToken = default);
}
