using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Application;

/// <summary>
/// Read side of the tutors resource: per-tutor booking counts for a day and the
/// over-the-6-limit flag.
/// </summary>
public interface ITutorService
{
    Task<Result<TutorLoadsResponse>> GetLoadsForDayAsync(
        DateOnly date, CancellationToken cancellationToken = default);
}
