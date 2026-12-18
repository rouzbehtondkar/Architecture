namespace ShopArchitecture.Application.Products;

// این قرارداد، راه ارتباط بخش برنامه با حافظه موقت محصولات است.
// لایه برنامه فقط این قرارداد را می‌شناسد و لازم نیست بداند اطلاعات در Redis یا جای دیگری نگهداری می‌شوند.
public interface IProductCache
{
    // اطلاعات یک محصول را با شناسه‌اش از حافظه موقت می‌خواند.
    // اگر داده‌ای با این شناسه وجود نداشته باشد، مقدار null برمی‌گرداند.
    Task<ProductResponse?> GetProductAsync(Guid id, CancellationToken cancellationToken);

    // اطلاعات یک محصول را در حافظه موقت ذخیره می‌کند.
    Task SetProductAsync(ProductResponse product, CancellationToken cancellationToken);

    // فهرست کامل محصولات را از حافظه موقت می‌خواند.
    // اگر فهرست هنوز ذخیره نشده یا منقضی شده باشد، مقدار null برمی‌گرداند.
    Task<IReadOnlyList<ProductResponse>?> GetProductsAsync(CancellationToken cancellationToken);

    // فهرست محصولات را در حافظه موقت ذخیره می‌کند.
    Task SetProductsAsync(IReadOnlyList<ProductResponse> products, CancellationToken cancellationToken);

    // اطلاعات مربوط به یک محصول مشخص را از حافظه موقت حذف می‌کند.
    Task RemoveProductAsync(Guid id, CancellationToken cancellationToken);

    // فهرست کامل محصولات را از حافظه موقت حذف می‌کند.
    // پس از افزودن، ویرایش یا حذف محصول باید این فهرست پاک شود تا اطلاعات قدیمی نمایش داده نشود.
    Task RemoveProductsAsync(CancellationToken cancellationToken);
}
