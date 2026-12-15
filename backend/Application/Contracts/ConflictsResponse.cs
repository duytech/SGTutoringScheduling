namespace TutoringScheduling.Application.Contracts;

public sealed class ConflictsResponse
{
    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }

    public List<BookingConflictDto> Conflicts { get; set; } = [];
}
