namespace AppointMe.Api.Models.Categories
{
    // Категория в ответе
    public class CategoryResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;
    }
}