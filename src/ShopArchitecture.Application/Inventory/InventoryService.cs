using ShopArchitecture.Application.Products; // برای دسترسی به قرارداد مخزن و کش محصولات.

namespace ShopArchitecture.Application.Inventory;

// این کلاس سناریوهای افزایش و کاهش موجودی را مستقل از سرویس محصولات اجرا می‌کند.
public sealed class InventoryService(
    IProductRepository productRepository,
    IProductCache productCache) : IInventoryService
{
    // موجودی محصول را افزایش می‌دهد و کش مرتبط را پاک می‌کند.
    public async Task<InventoryResponse?> IncreaseStockAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (product is null)
            return null;

        product.IncreaseStock(quantity);
        await productRepository.SaveChangesAsync(cancellationToken);

        await InvalidateProductCacheAsync(productId, cancellationToken);

        return new InventoryResponse(product.Id, product.Name, product.Stock);
    }

    // موجودی محصول را کاهش می‌دهد و کش مرتبط را پاک می‌کند.
    public async Task<InventoryResponse?> DecreaseStockAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (product is null)
            return null;

        product.DecreaseStock(quantity);
        await productRepository.SaveChangesAsync(cancellationToken);

        await InvalidateProductCacheAsync(productId, cancellationToken);

        return new InventoryResponse(product.Id, product.Name, product.Stock);
    }

    // چون موجودی هم در جزئیات محصول و هم در فهرست نمایش داده می‌شود، هر دو کش پاک می‌شوند.
    private async Task InvalidateProductCacheAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        await productCache.RemoveProductAsync(productId, cancellationToken);
        await productCache.RemoveProductsAsync(cancellationToken);
    }
}
