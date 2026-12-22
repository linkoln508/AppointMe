namespace AppointMe.Application.Models.Schedule;

public class SlotsResponse
{
    public DateOnly Date { get; set; }
    public Guid ServiceId { get; set; }
    public int DurationMinutes { get; set; }
    public List<string> Slots { get; set; } = new();
}
