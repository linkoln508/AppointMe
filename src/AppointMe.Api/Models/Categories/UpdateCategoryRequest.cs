using System.ComponentModel.DataAnnotations;

namespace AppointMe.Api.Models.Categories
{
    // Админ присылает при редактировании
    public class UpdateCategoryRequest
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Slug { get; set; } = string.Empty;
    }
}