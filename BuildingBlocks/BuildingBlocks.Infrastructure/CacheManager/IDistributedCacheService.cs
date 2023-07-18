namespace BuildingBlocks.Infrastructure.CacheManager;

public interface IDistributedCacheService
{
    Task<T?> GetOrSetAsync<T>(string key, Func<Task<T?>> getItemCallback, TimeSpan cacheDuration);
    Task<T?> GetFromCacheAsync<T>(string key);
    Task RemoveAsync(string key);
}

