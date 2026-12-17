using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using ShopArchitecture.Application.Products;

namespace ShopArchitecture.Infrastructure.Caching;

// پیاده‌سازی قرارداد کش محصولات با Redis از طریق IDistributedCache.
public sealed class RedisProductCache(IDistributedCache cache) : IProductCache
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    private const string ProductsListKey = "products:all";

    public async Task<ProductResponse?> GetProductAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var json = await cache.GetStringAsync(ProductKey(id), cancellationToken);
        return json is null ? null : JsonSerializer.Deserialize<ProductResponse>(json);
    }

    public Task SetProductAsync(ProductResponse product, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(product);
        return cache.SetStringAsync(
            ProductKey(product.Id),
            json,
            CreateOptions(),
            cancellationToken);
    }

    public async Task<IReadOnlyList<ProductResponse>?> GetProductsAsync(
        CancellationToken cancellationToken)
    {
        var json = await cache.GetStringAsync(ProductsListKey, cancellationToken);
        return json is null
            ? null
            : JsonSerializer.Deserialize<List<ProductResponse>>(json);
    }

    public Task SetProductsAsync(
        IReadOnlyList<ProductResponse> products,
        CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(products);
        return cache.SetStringAsync(
            ProductsListKey,
            json,
            CreateOptions(),
            cancellationToken);
    }

    public Task RemoveProductAsync(Guid id, CancellationToken cancellationToken) =>
        cache.RemoveAsync(ProductKey(id), cancellationToken);

    public Task RemoveProductsAsync(CancellationToken cancellationToken) =>
        cache.RemoveAsync(ProductsListKey, cancellationToken);

    private static string ProductKey(Guid id) => $"products:{id}";

    private static DistributedCacheEntryOptions CreateOptions() =>
        new()
        {
            AbsoluteExpirationRelativeToNow = CacheDuration
        };
}
