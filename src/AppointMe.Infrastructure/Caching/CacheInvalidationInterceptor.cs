using AppointMe.Application.Caching;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AppointMe.Infrastructure.Caching;

public class CacheInvalidationInterceptor : SaveChangesInterceptor
{
    private readonly ICacheService _cache;

    // набор без повторов
    private readonly HashSet<string> _keys = new();

    public CacheInvalidationInterceptor(ICacheService cache)
    {
        _cache = cache;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        CollectKeys(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        foreach (var key in _keys)
        {
            await _cache.RemoveAsync(key);
        }

        _keys.Clear();
        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    
    public override Task SaveChangesFailedAsync(
        DbContextErrorEventData eventData,
        CancellationToken cancellationToken = default)
    {
        _keys.Clear();
        return base.SaveChangesFailedAsync(eventData, cancellationToken);
    }

    private void CollectKeys(DbContext? context)
    {
        if (context == null)
        {
            return;
        }

        // ChangeTracker - все сущности и их состояние
        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State != EntityState.Added && entry.State != EntityState.Modified && entry.State != EntityState.Deleted)
            {
                continue;
            }

            switch (entry.Entity)
            {
                case Business business:
                    _keys.Add(CacheKeys.BusinessDetails(business.Id));
                    _keys.Add(CacheKeys.Cities);
                    break;
                case Service service:
                    _keys.Add(CacheKeys.BusinessDetails(service.BusinessId));
                    break;
                case WorkingHours hours:
                    _keys.Add(CacheKeys.BusinessDetails(hours.BusinessId));
                    break;
                case Category:
                    _keys.Add(CacheKeys.Categories);
                    break;
            }
        }
    }
}
