using TutoringScheduling.Api.Contracts;
using TutoringScheduling.Api.Extensions;
using TutoringScheduling.Application;
using TutoringScheduling.Application.Contracts;

namespace TutoringScheduling.Api.Endpoints.Bookings;

public static class MoveBookingEndpoint
{
    public static IEndpointRouteBuilder MapMoveBookingEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/bookings/{id}/move", async (
            string id,
            MoveBookingRequest request,
            IMoveBookingService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.MoveAsync(id, request, cancellationToken);

            // Every other outcome fits the shared envelope; a blocking clash carries
            // its conflicts too (mirrors the old MoveRejectedResponse contract), so it
            // gets its own shape rather than growing the shared ApiError. Status is
            // still 200 — the client tells this apart from success via error.code.
            if (result.Error is MoveConflictError conflictError)
            {
                return Results.Ok(new
                {
                    data = (MoveBookingResponse?)null,
                    error = new ApiConflictError(conflictError.Code, conflictError.Message, conflictError.Conflicts),
                });
            }

            return result.ToHttpResult();
        });

        return endpoints;
    }
}
