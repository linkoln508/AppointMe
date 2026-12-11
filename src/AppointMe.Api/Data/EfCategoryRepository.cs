using AppointMe.Api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using AppointMe.Api.Models.Categories;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace AppointMe.Api.Data;
public class EfCategoryRepository : ICategoryRepository
{
    private readonly AppointMeDbContext _db;
    private readonly IMapper _mapper;

    public EfCategoryRepository(AppointMeDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<List<CategoryResponse>> GetAllAsync()
    {
        return await _db.Categories
            .OrderBy(c => c.Name)
            .ProjectTo<CategoryResponse>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<int> CreateAsync(Category category)
    {
        _db.Categories.Add(category);
        await SaveAsync();
        return category.Id;
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        var existing = await _db.Categories.FindAsync(category.Id);
        if (existing == null)
        {
            return false;
        }

        existing.Name = category.Name;
        existing.Slug = category.Slug;
        await SaveAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Categories.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _db.Categories.Remove(existing);
        await SaveAsync();
        return true;
    }

    // сохранить и распаковать ошибку PostgreSQL
    private async Task SaveAsync()
    {
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg)
        {
            throw pg;
        }
    }
}