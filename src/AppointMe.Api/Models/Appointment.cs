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
        public DateTime CreatedAt { get; set; }      // ставит сервер
        public DateTime? CancelledAt { get; set; }
    }
}