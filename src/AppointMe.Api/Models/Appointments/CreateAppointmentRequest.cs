namespace AppointMe.Api.Models.Appointments;

// Что присылает клиент, чтобы записаться.
public class CreateAppointmentRequest
{
    public Guid BusinessId { get; set; }

    public Guid ServiceId { get; set; }

    // Дата и время начала визита, местное время бизнеса, например "2026-12-03T10:00:00"
    public DateTime StartTime { get; set; }
}
