namespace ShopArchitecture.Application.Products;

// قرارداد کش محصولات؛ Application فقط این قرارداد را می‌شناسد و به Redis وابسته نیست.
public interface IProductCache
{
    Task<ProductResponse?> GetProductAsync(Guid id, CancellationToken cancellationToken);
    Task SetProductAsync(ProductResponse product, CancellationToken cancellationToken);
    Task<IReadOnlyList<ProductResponse>?> GetProductsAsync(CancellationToken cancellationToken);
    Task SetProductsAsync(IReadOnlyList<ProductResponse> products, CancellationToken cancellationToken);
    Task RemoveProductAsync(Guid id, CancellationToken cancellationToken);
    Task RemoveProductsAsync(CancellationToken cancellationToken);
}
