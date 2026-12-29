using AppointMe.Application.Caching;
using Microsoft.Extensions.Options;

namespace AppointMe.Application.Services;

public class CatalogService
{
    private readonly IBusinessRepository _businesses;
    private readonly ICategoryRepository _categories;
    private readonly ICacheService _cache;
    private readonly CacheOptions _options;

    public CatalogService(
        IBusinessRepository businesses,
        ICategoryRepository categories,
        ICacheService cache,
        IOptions<CacheOptions> options)
    {
        _businesses = businesses;
        _categories = categories;
        _cache = cache;
        _options = options.Value;
    }

    public async Task<BusinessDetailsResponse?> GetBusinessDetailsAsync(Guid id)
    {
        var key = CacheKeys.BusinessDetails(id);

        var cached = await _cache.GetAsync<BusinessDetailsResponse>(key);
        if (cached != null)
        {
            return cached;
        }

        var business = await _businesses.GetByIdWithServicesAsync(id);
        if (business != null)
        {
            await _cache.SetAsync(key, business, TimeSpan.FromMinutes(_options.BusinessDetailsMinutes));
        }

        return business;
    }

    public async Task<List<CategoryResponse>> GetCategoriesAsync()
    {
        var cached = await _cache.GetAsync<List<CategoryResponse>>(CacheKeys.Categories);
        if (cached != null)
        {
            return cached;
        }

        var categories = await _categories.GetAllAsync();
        await _cache.SetAsync(CacheKeys.Categories, categories, TimeSpan.FromMinutes(_options.CategoriesMinutes));
        return categories;
    }

    public async Task<List<string>> GetCitiesAsync()
    {
        var cached = await _cache.GetAsync<List<string>>(CacheKeys.Cities);
        if (cached != null)
        {
            return cached;
        }

        var cities = await _businesses.GetCitiesAsync();
        await _cache.SetAsync(CacheKeys.Cities, cities, TimeSpan.FromMinutes(_options.CitiesMinutes));
        return cities;
    }
}