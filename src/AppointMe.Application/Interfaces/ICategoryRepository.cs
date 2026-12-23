
namespace AppointMe.Application.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<CategoryResponse>> GetAllAsync();

        Task<Category?> GetByIdAsync(int id);

        Task<int> CreateAsync(Category category);

        Task<bool> UpdateAsync(Category category);

        Task<bool> DeleteAsync(int id);
    }
}