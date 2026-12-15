namespace ShopArchitecture.Application.Inventory;

// این قرارداد فقط عملیات مربوط به مدیریت موجودی را تعریف می‌کند.
public interface IInventoryService
{
    // سناریوی افزایش موجودی؛ اگر محصول پیدا نشود null برمی‌گرداند.
    Task<InventoryResponse?> IncreaseStockAsync(Guid productId, int quantity, CancellationToken cancellationToken);

    // سناریوی کاهش موجودی؛ اگر محصول پیدا نشود null برمی‌گرداند.
    Task<InventoryResponse?> DecreaseStockAsync(Guid productId, int quantity, CancellationToken cancellationToken);
}
