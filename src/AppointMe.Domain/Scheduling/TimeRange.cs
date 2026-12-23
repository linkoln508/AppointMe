namespace AppointMe.Domain.Scheduling;

public class TimeRange
{
    public TimeOnly Start { get; set; }
    public TimeOnly End { get; set; }

    public bool Overlaps(TimeRange other)
    {
        return Start < other.End && other.Start < End;
    }
}