namespace AppointMe.Api.Models
{
    // Запись клиента
    public class Appointment
    {
        public Guid Id { get; set; }
        public Guid BusinessId { get; set; }
        public Guid ServiceId { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Confirmed;
        public DateTime CreatedAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        // null - отменили \ причина отказа
        public string? Cancel(DateTime now)
        {
            if (Status != AppointmentStatus.Confirmed)
            {
                return "Only confirmed appointments can be cancelled."; // Отменена или завершена
            }

            if (StartTime <= now) // Началась или прошла
            {
                return "Past appointments cannot be cancelled.";
            }

            Status = AppointmentStatus.Cancelled;
            CancelledAt = now;
            return null;
        }

        // null = отметили, иначе причина отказа
        public string? Complete(DateTime now)
        {
            if (Status != AppointmentStatus.Confirmed) // Не подтверждена?
            {
                return "Only confirmed appointments can be completed.";
            }

            if (EndTime > now) // Не закончился?
            {
                return "Appointment has not ended yet.";
            }

            Status = AppointmentStatus.Completed;
            return null;
        }
    }
}