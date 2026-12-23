namespace AppointMe.Application.Models.Services
{
    public class CreateServiceRequest
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }
    }
}