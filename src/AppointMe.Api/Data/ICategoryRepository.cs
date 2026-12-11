using AppointMe.Api.Models;
using AppointMe.Api.Models.Categories;

namespace AppointMe.Api.Data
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