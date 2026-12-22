namespace AppointMe.Application.Models.Categories
{
    public class UpdateCategoryRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;
    }
}