using System.ComponentModel.DataAnnotations;

namespace AppointMe.Api.Models.Appointments;

// Что присылает клиент, чтобы записаться.
public class CreateAppointmentRequest
{
    [Required]
    public Guid BusinessId { get; set; }

    [Required]
    public Guid ServiceId { get; set; }

    // Дата и время начала визита, местное время бизнеса, например "2026-12-03T10:00:00"
    [Required]
    public DateTime StartTime { get; set; }
}
