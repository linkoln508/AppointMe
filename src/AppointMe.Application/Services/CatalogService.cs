using AppointMe.Application.Caching;
using Microsoft.Extensions.Options;

namespace AppointMe.Application.Services;

public class CatalogService
{
    private readonly IBusinessRepository _businesses;
    private readonly ICacheService _cache;
    private readonly CacheOptions _options;

    public CatalogService(
        IBusinessRepository businesses,
        ICacheService cache,
        IOptions<CacheOptions> options)
    {
        _businesses = businesses;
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
}