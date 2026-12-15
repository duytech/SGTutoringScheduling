namespace TutoringScheduling.Application.Contracts;

public sealed class BookingHistoryResponse
{
    public required BookingDto Lesson { get; set; }

    public List<BookingEventDto> Events { get; set; } = [];
}
