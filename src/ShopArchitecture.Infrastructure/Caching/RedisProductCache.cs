using System.Text.Json; // برای تبدیل اطلاعات محصول به متن و بازگرداندن آن از متن.
using Microsoft.Extensions.Caching.Distributed; // قرارداد عمومی کار با حافظه موقت توزیع‌شده، از جمله Redis.
using ShopArchitecture.Application.Products; // برای پیاده‌سازی قرارداد کشی که در لایه برنامه تعریف شده است.

namespace ShopArchitecture.Infrastructure.Caching;

// این کلاس قرارداد IProductCache را با کمک Redis پیاده‌سازی می‌کند.
// بنابراین لایه برنامه فقط با قرارداد کار می‌کند و جزئیات Redis در این لایه باقی می‌ماند.
public sealed class RedisProductCache(IDistributedCache cache) : IProductCache
{
    // هر داده حداکثر پنج دقیقه در حافظه موقت باقی می‌ماند.
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    // کلید ثابت برای نگهداری فهرست کامل محصولات.
    private const string ProductsListKey = "products:all";

    // تلاش می‌کند اطلاعات یک محصول را با شناسه آن از Redis بخواند.
    public async Task<ProductResponse?> GetProductAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        // برای هر محصول یک کلید جداگانه ساخته می‌شود؛ مثلاً products:شناسه‌محصول.
        var json = await cache.GetStringAsync(ProductKey(id), cancellationToken);

        // اگر کلید در Redis وجود نداشته باشد، یعنی داده در حافظه موقت نیست.
        // در غیر این صورت متن ذخیره‌شده به شیء پاسخ محصول تبدیل می‌شود.
        return json is null ? null : JsonSerializer.Deserialize<ProductResponse>(json);
    }

    // اطلاعات یک محصول را در Redis قرار می‌دهد.
    public Task SetProductAsync(ProductResponse product, CancellationToken cancellationToken)
    {
        // Redis در این روش متن ذخیره می‌کند؛ پس شیء محصول را به متن تبدیل می‌کنیم.
        var json = JsonSerializer.Serialize(product);

        // اطلاعات با کلید اختصاصی محصول و زمان انقضای تعیین‌شده ذخیره می‌شود.
        return cache.SetStringAsync(
            ProductKey(product.Id),
            json,
            CreateOptions(),
            cancellationToken);
    }

    // تلاش می‌کند فهرست کامل محصولات را از Redis بخواند.
    public async Task<IReadOnlyList<ProductResponse>?> GetProductsAsync(
        CancellationToken cancellationToken)
    {
        // فهرست همه محصولات با یک کلید مشترک نگهداری می‌شود.
        var json = await cache.GetStringAsync(ProductsListKey, cancellationToken);

        // نبودن متن یعنی فهرست در حافظه موقت موجود نیست؛
        // در غیر این صورت متن به فهرستی از پاسخ محصولات تبدیل می‌شود.
        return json is null
            ? null
            : JsonSerializer.Deserialize<List<ProductResponse>>(json);
    }

    // فهرست محصولات را در Redis ذخیره می‌کند.
    public Task SetProductsAsync(
        IReadOnlyList<ProductResponse> products,
        CancellationToken cancellationToken)
    {
        // فهرست اشیاء به متن تبدیل می‌شود تا قابل ذخیره‌سازی باشد.
        var json = JsonSerializer.Serialize(products);

        // فهرست با کلید ثابت و زمان انقضای پنج دقیقه‌ای ذخیره می‌شود.
        return cache.SetStringAsync(
            ProductsListKey,
            json,
            CreateOptions(),
            cancellationToken);
    }

    // فقط داده مربوط به محصولی با شناسه مشخص را حذف می‌کند.
    public Task RemoveProductAsync(Guid id, CancellationToken cancellationToken) =>
        cache.RemoveAsync(ProductKey(id), cancellationToken);

    // نسخه ذخیره‌شده فهرست کامل محصولات را حذف می‌کند.
    public Task RemoveProductsAsync(CancellationToken cancellationToken) =>
        cache.RemoveAsync(ProductsListKey, cancellationToken);

    // کلید هر محصول را به شکل یکسان می‌سازد تا هنگام خواندن، ذخیره و حذف اشتباه نشود.
    private static string ProductKey(Guid id) => $"products:{id}";

    // تنظیمات انقضای داده را می‌سازد.
    // انقضای مطلق یعنی پنج دقیقه پس از ذخیره، داده منقضی می‌شود؛ حتی اگر در این مدت خوانده شود.
    private static DistributedCacheEntryOptions CreateOptions() =>
        new()
        {
            AbsoluteExpirationRelativeToNow = CacheDuration
        };
}
