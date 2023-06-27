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

    public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> getItemCallback, TimeSpan cacheDuration)
    {
        var item = await GetFromCacheAsync<T>(key);
        if (item != null)
        {
            return item;
        }

        item = await getItemCallback();

        if (item != null)
        {
            await SetInCacheAsync(key, item, cacheDuration);
        }

        return item;
    }

    public async Task<T> GetFromCacheAsync<T>(string key)
    {
        var serializedItem = await _distributedCache.GetStringAsync(key);
        if (serializedItem != null)
        {
            return serializedItem.DeserializeJson<T>();
        }

        return default;
    }

    public async Task SetInCacheAsync<T>(string key, T item, TimeSpan cacheDuration)
    {
        var serializedItem = item.SerializeJson();
        _distributedCache.SetString(key, serializedItem, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = cacheDuration
        });
    }

    public async Task<T> GetInCacheAsync<T>(string key, Func<Task<T>> getItemCallback, TimeSpan cacheDuration)
    {
        var item = await GetFromCacheAsync<T>(key);
        if (item != null)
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
