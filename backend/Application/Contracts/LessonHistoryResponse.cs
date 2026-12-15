namespace TutoringScheduling.Application.Contracts;

public sealed class LessonHistoryResponse
{
    public required BookingDto Lesson { get; set; }

    public List<LessonEventDto> Events { get; set; } = [];
}
