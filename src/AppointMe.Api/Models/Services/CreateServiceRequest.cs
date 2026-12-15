namespace AppointMe.Api.Models.Services
{
    // Что прри создании услуги
    public class CreateServiceRequest
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }
    }
}