using AppointMe.Api.Models.Services;

namespace AppointMe.Api.Models.Businesses
{
    // Страница бизнеса
    public class BusinessDetailsResponse
    {
        public Guid Id { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string City { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string? Phone { get; set; }

        // услуги бизнеса в конверте
        public List<ServiceResponse> Services { get; set; } = new List<ServiceResponse>();
    }
}