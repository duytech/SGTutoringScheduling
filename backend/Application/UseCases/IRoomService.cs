using TutoringScheduling.Application.Common;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Application;

/// <summary>
/// Read side of the rooms resource: the centre's rooms, ordered by id.
/// </summary>
public interface IRoomService
{
    Task<Result<RoomsResponse>> GetRoomsAsync(CancellationToken cToken = default);
}
