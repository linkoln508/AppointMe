namespace AppointMe.Api.Models.Categories
{
    // Админ присылает при создании
    public class CreateCategoryRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;
    }
}