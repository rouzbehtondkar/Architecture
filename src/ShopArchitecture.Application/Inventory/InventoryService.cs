using ShopArchitecture.Application.Products; // برای استفاده از قرارداد دسترسی به محصولات.

namespace ShopArchitecture.Application.Inventory;

// این کلاس سناریوهای افزایش و کاهش موجودی را مستقل از سرویس محصولات اجرا می‌کند.
// قوانین اصلی موجودی همچنان در موجودیت Product قرار دارند.
public sealed class InventoryService(IProductRepository productRepository) : IInventoryService
{
    // این متد سناریوی افزایش موجودی را اجرا می‌کند.
    public async Task<InventoryResponse?> IncreaseStockAsync(
        Guid productId, // شناسه محصول موردنظر.
        int quantity, // تعداد واحدهایی که باید اضافه شوند.
        CancellationToken cancellationToken)
    {
        // ابتدا محصول را از مخزن دریافت می‌کنیم.
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);

        // اگر محصول پیدا نشد، نتیجه خالی برمی‌گردانیم.
        if (product is null)
            return null;

        // قانون افزایش موجودی را در خود موجودیت محصول اجرا می‌کنیم.
        product.IncreaseStock(quantity);

        // موجودی جدید را در دیتابیس ذخیره می‌کنیم.
        await productRepository.SaveChangesAsync(cancellationToken);

        // نتیجه عملیات را به مدل پاسخ مخصوص موجودی تبدیل می‌کنیم.
        return new InventoryResponse(product.Id, product.Name, product.Stock);
    }

    // این متد سناریوی کاهش موجودی را اجرا می‌کند.
    public async Task<InventoryResponse?> DecreaseStockAsync(
        Guid productId, // شناسه محصول موردنظر.
        int quantity, // تعداد واحدهایی که باید کم شوند.
        CancellationToken cancellationToken)
    {
        // ابتدا محصول را از مخزن دریافت می‌کنیم.
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);

        // اگر محصول پیدا نشد، نتیجه خالی برمی‌گردانیم.
        if (product is null)
            return null;

        // قانون کاهش موجودی در Domain بررسی می‌شود؛ موجودی منفی مجاز نیست.
        product.DecreaseStock(quantity);

        // موجودی جدید را در دیتابیس ذخیره می‌کنیم.
        await productRepository.SaveChangesAsync(cancellationToken);

        // نتیجه عملیات را به مدل پاسخ مخصوص موجودی تبدیل می‌کنیم.
        return new InventoryResponse(product.Id, product.Name, product.Stock);
    }
}
