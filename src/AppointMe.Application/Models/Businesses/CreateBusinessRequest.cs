namespace AppointMe.Application.Models.Businesses
{
    public class CreateBusinessRequest
    {
        public int CategoryId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string City { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string? Phone { get; set; }
    }
}