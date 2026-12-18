using ShopArchitecture.Application.Inventory.Events;
using ShopArchitecture.Application.Messaging;
using ShopArchitecture.Application.Products;

namespace ShopArchitecture.Application.Inventory;

// این کلاس عملیات افزایش و کاهش موجودی را انجام می‌دهد.
// قوانین اصلی معتبر بودن تغییر موجودی در خود موجودیت محصول در لایه دامنه قرار دارند.
public sealed class InventoryService(
    IProductRepository productRepository,
    IProductCache productCache,
    IEventPublisher eventPublisher) : IInventoryService
{
    // تعداد موجودی محصول را افزایش می‌دهد.
    public async Task<InventoryResponse?> IncreaseStockAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        // محصول را از دیتابیس پیدا می‌کنیم.
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (product is null)
            return null;

        // افزایش موجودی از طریق متد دامنه انجام می‌شود تا قواعد کسب‌وکار رعایت شوند.
        product.IncreaseStock(quantity);
        await productRepository.SaveChangesAsync(cancellationToken);

        // پاسخ‌های ذخیره‌شده‌ای که موجودی قبلی را نشان می‌دهند باید حذف شوند.
        await InvalidateProductCacheAsync(productId, cancellationToken);

        // نتیجه عملیات را با شناسه، نام و موجودی جدید برمی‌گردانیم.
        return new InventoryResponse(product.Id, product.Name, product.Stock);
    }

    // تعداد موجودی محصول را کاهش می‌دهد.
    public async Task<InventoryResponse?> DecreaseStockAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        // محصول را از دیتابیس پیدا می‌کنیم.
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (product is null)
            return null;

        // موجودی قبلی را برای قرار دادن در پیام رویداد نگه می‌داریم.
        var previousStock = product.Stock;

        // کاهش موجودی در دامنه انجام می‌شود؛ منفی شدن موجودی همان‌جا کنترل می‌شود.
        product.DecreaseStock(quantity);
        await productRepository.SaveChangesAsync(cancellationToken);

        // کش جزئیات و فهرست محصولات را پاک می‌کنیم تا موجودی قبلی نمایش داده نشود.
        await InvalidateProductCacheAsync(productId, cancellationToken);

        // پس از ذخیره تغییر در دیتابیس، رویداد کاهش موجودی را منتشر می‌کنیم.
        // اگر RabbitMQ غیرفعال باشد، پیاده‌سازی جایگزین فقط رویداد را نادیده می‌گیرد.
        await eventPublisher.PublishAsync(
            new ProductStockDecreasedEvent(
                product.Id,
                product.Name,
                quantity,
                previousStock,
                product.Stock,
                DateTime.UtcNow),
            cancellationToken);

        return new InventoryResponse(product.Id, product.Name, product.Stock);
    }

    // هر دو محل نگهداری اطلاعات محصول را پاک می‌کند.
    // موجودی در صفحه جزئیات و همچنین در فهرست محصولات نمایش داده می‌شود.
    private async Task InvalidateProductCacheAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        // حذف اطلاعات کش‌شده همین محصول.
        await productCache.RemoveProductAsync(productId, cancellationToken);

        // حذف فهرست کش‌شده؛ چون موجودی یکی از فیلدهای داخل فهرست نیز هست.
        await productCache.RemoveProductsAsync(cancellationToken);
    }
}
