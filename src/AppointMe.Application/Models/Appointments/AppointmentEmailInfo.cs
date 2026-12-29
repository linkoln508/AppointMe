namespace AppointMe.Application.Models.Appointments;

public class AppointmentEmailInfo
{
    public Guid AppointmentId { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string BusinessName { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string ServiceName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public DateTime StartTime { get; set; }
}