namespace ShopArchitecture.Application.Inventory;

// این قرارداد عملیات مربوط به مدیریت موجودی را تعریف می‌کند.
// کنترلر فقط این قرارداد را می‌شناسد و به جزئیات اجرای عملیات وابسته نیست.
public interface IInventoryService
{
    // سناریوی افزایش موجودی؛ اگر محصول پیدا نشود null برمی‌گرداند.
    Task<InventoryResponse?> IncreaseStockAsync(Guid productId, int quantity, CancellationToken cancellationToken);

    // سناریوی کاهش موجودی؛ اگر محصول پیدا نشود null برمی‌گرداند.
    // اگر موجودی کافی نباشد، قانون دامنه خطا ایجاد می‌کند.
    Task<InventoryResponse?> DecreaseStockAsync(Guid productId, int quantity, CancellationToken cancellationToken);
}
