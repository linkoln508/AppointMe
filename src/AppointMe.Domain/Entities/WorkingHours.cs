namespace AppointMe.Domain.Entities
{
    public class WorkingHours
    {
        public Guid Id { get; set; }

        public Guid BusinessId { get; set; }

        public DayOfWeek DayOfWeek { get; set; }

        public bool IsClosed { get; set; }

        public TimeOnly? OpenTime { get; set; }
        public TimeOnly? CloseTime { get; set; }

        public TimeOnly? BreakStart { get; set; }
        public TimeOnly? BreakEnd { get; set; }

        public static WorkingHours ForDay(IEnumerable<WorkingHours> week, DayOfWeek day)
        {
            var row = week.FirstOrDefault(w => w.DayOfWeek == day);

            return row ?? new WorkingHours { DayOfWeek = day, IsClosed = true };
        }
    }
}