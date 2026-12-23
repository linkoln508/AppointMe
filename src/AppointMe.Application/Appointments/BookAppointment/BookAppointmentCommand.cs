using MediatR;

namespace AppointMe.Application.Appointments.BookAppointment;

public class BookAppointmentCommand : IRequest<AppointmentResponse>
{
    public Guid BusinessId { get; set; }
    public Guid ServiceId { get; set; }
    public DateTime StartTime { get; set; }
}
