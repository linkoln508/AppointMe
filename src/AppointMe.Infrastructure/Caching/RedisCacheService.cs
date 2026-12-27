using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace AppointMe.Infrastructure.Caching;

public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<RedisCacheService> _logger;

    public RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        try
        {
            var json = await _cache.GetStringAsync(key);
            if (json == null)
            {
                _logger.LogDebug("Cache miss {CacheKey}", key);
                return default;
            }

            _logger.LogDebug("Cache hit {CacheKey}", key);
            return JsonSerializer.Deserialize<T>(json); // JSON в объект
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache unavailable, reading {CacheKey} from the database", key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl)
    {
        try
        {
            var json = JsonSerializer.Serialize(value); // объект в JSON
            await _cache.SetStringAsync(key, json, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = ttl 
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache unavailable, {CacheKey} not saved", key);
        }
    }

    public async Task RemoveAsync(string key)
    {
        try
        {
            await _cache.RemoveAsync(key);
            _logger.LogDebug("Cache removed {CacheKey}", key);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache unavailable, {CacheKey} not removed", key);
        }
    }
}