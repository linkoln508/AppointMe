using System.ComponentModel.DataAnnotations;

namespace AppointMe.Api.Models.Businesses
{
    public class UpdateBusinessRequest
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(30)]
        [RegularExpression(@"^[0-9 +]*$",
             ErrorMessage = "Phone can contain only digits, spaces and +.")]
        public string? Phone { get; set; }
    }
}