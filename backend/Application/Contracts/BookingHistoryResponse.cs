namespace TutoringScheduling.Application.Contracts;

public sealed class BookingHistoryResponse
{
    public required BookingDto Booking { get; set; }

    public List<BookingEventDto> Events { get; set; } = [];
}
