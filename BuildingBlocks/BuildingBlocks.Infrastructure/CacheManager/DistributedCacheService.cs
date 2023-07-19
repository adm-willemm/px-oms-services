using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.Extensions.Caching.Distributed;

namespace BuildingBlocks.Infrastructure.CacheManager;

public class DistributedCacheService : IDistributedCacheService
{
    private readonly IDistributedCache _distributedCache;

    public DistributedCacheService(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }

    public async Task<T?> GetOrSetAsync<T>(string key, Func<Task<T?>> getItemCallback, TimeSpan cacheDuration)
    {
        var item = await GetFromCacheAsync<T?>(key);
        if (item.IsNotNull())
        {
            return item;
        }

        item = await getItemCallback();

        if (item.IsNotNull())
        {
            await SetInCacheAsync(key, item, cacheDuration);
        }

        return item;
    }

    public async Task<T?> GetFromCacheAsync<T>(string key)
    {
        var serializedItem = await _distributedCache.GetStringAsync(key);
        if (serializedItem.IsNotNull())
        {
            return serializedItem.DeserializeJson<T>();
        }

        return default;
    }

    public async Task SetInCacheAsync<T>(string key, T item, TimeSpan cacheDuration)
    {
        string? serializedItem = item.SerializeJson();
        if (serializedItem.IsNotNull())
        {
            await _distributedCache.SetStringAsync(key, serializedItem, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = cacheDuration
            });
        }
    }

    public async Task<T?> GetInCacheAsync<T>(string key, Func<Task<T>> getItemCallback, TimeSpan cacheDuration)
    {
        var item = await GetFromCacheAsync<T>(key);
        if (item.IsNotNull())
        {
            return item;
        }
        return default;
    }

    public async Task RemoveAsync(string key)
    {
        await _distributedCache.RemoveAsync(key);
    }
}
