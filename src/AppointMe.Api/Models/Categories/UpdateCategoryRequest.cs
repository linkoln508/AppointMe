namespace AppointMe.Api.Models.Categories
{
    // Админ присылает при редактировании
    public class UpdateCategoryRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;
    }
}