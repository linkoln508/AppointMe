namespace AppointMe.Api.Models.Schedule;

public class WorkingDayDto
{
    public DayOfWeek DayOfWeek { get; set; }
    public bool IsClosed { get; set; }
    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }
    public TimeOnly? BreakStart { get; set; }
    public TimeOnly? BreakEnd { get; set; }

    // расписание одного дня из недели бизнеса; нет строки — выходной
    public static WorkingDayDto ForDay(IEnumerable<WorkingHours> week, DayOfWeek day)
    {
        var row = week.FirstOrDefault(w => w.DayOfWeek == day);

        if (row == null)
        {
            return new WorkingDayDto { DayOfWeek = day, IsClosed = true };
        }

        return new WorkingDayDto
        {
            DayOfWeek = row.DayOfWeek,
            IsClosed = row.IsClosed,
            OpenTime = row.OpenTime,
            CloseTime = row.CloseTime,
            BreakStart = row.BreakStart,
            BreakEnd = row.BreakEnd
        };
    }
}
