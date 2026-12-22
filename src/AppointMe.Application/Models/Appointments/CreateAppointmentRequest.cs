namespace AppointMe.Application.Models.Appointments;

// Присылает клиент чтобы записаться
public class CreateAppointmentRequest
{
    public Guid BusinessId { get; set; }

    public Guid ServiceId { get; set; }

    public DateTime StartTime { get; set; }
}
