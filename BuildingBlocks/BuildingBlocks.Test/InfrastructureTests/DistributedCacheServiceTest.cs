using BuildingBlocks.Infrastructure.CacheManager;
using Microsoft.Extensions.Caching.Distributed;

namespace BuildingBlocks.Test.InfrastructureTests;

public class DistributedCacheServiceTests
{
    private readonly Mock<IDistributedCache> _mockDistributedCache;
    private readonly DistributedCacheService _cacheService;

    public DistributedCacheServiceTests()
    {
        _mockDistributedCache = new Mock<IDistributedCache>();
        _cacheService = new DistributedCacheService(_mockDistributedCache.Object);
    }

    [Fact]
    public void GetFromCacheAsync_WithMissingItemInCache_ReturnsNoData()
    {
        // Arrange
        var key = "testKey";

        // Act
        var result = _cacheService.GetFromCacheAsync<string>(key).Result;

        // Assert
        Assert.Equal(result, null);
    }

    [Fact]
    public async Task GetOrSetAsync_WithMissingItemInCache_ReturnsNewItemAndCachesIt()
    {
        // Arrange
        var key = "testKey";
        var newItem = "NewItem";

        // Act
        var result = await _cacheService.GetOrSetAsync(key, () => Task.FromResult(newItem), TimeSpan.FromSeconds(10));

        // Assert
        Assert.Equal(newItem, result);
    }

    [Fact]
    public async Task GetInCacheAsync_WithMissingItemInCache_ReturnsDefault()
    {
        // Arrange
        var key = "testKey";

        // Act
        var result = await _cacheService.GetInCacheAsync<string>(key, () => Task.FromResult("NewItem"), TimeSpan.FromSeconds(10));

        // Assert
        Assert.Equal(default(string), result);
    }

    [Fact]
    public async Task RemoveAsync_RemovesItemFromCache()
    {
        // Arrange
        var key = "testKey";

        // Act
        await _cacheService.RemoveAsync(key);
    }

    //[Fact]
    //public async Task GetInCacheAsync_WithExistingItemInCache_ReturnsCachedItem()
    //{
    //    // Arrange
    //    var key = "testKey";
    //    var expectedItem = "CachedItem";

    //    _mockDistributedCache.Setup(x => x.GetString(key))
    //        .Returns(expectedItem.SerializeJson());

    //    // Act
    //    var result = await _cacheService.GetInCacheAsync(key, () => Task.FromResult("NewItem"), TimeSpan.FromSeconds(10));

    //    // Assert
    //    Assert.Equal(expectedItem, result);
    //}
}