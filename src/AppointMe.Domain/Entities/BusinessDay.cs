namespace AppointMe.Domain.Entities;

// одна строка на бизнес + день
public class BusinessDay
{
    public Guid BusinessId { get; set; }
    public DateOnly Date { get; set; }
    public int AppointmentsCount { get; set; }
    public uint Version { get; set; }
}