using TutoringScheduling.Api.Extensions;
using TutoringScheduling.Application;

namespace TutoringScheduling.Api.Endpoints.Bookings;

public static class BookingHistoryEndpoint
{
    public static IEndpointRouteBuilder MapBookingHistoryEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/bookings/{id}/history", async (
            string id,
            IScheduleService schedule,
            CancellationToken cancellationToken) =>
        {
            var result = await schedule.GetBookingHistoryAsync(id, cancellationToken);
            return result.ToHttpResult();
        });

        return endpoints;
    }
}
