namespace ShopArchitecture.Application.Products;

// این قرارداد فهرست کارهایی را مشخص می‌کند که بخش محصولات برنامه ارائه می‌دهد.
// اینترفیس فقط می‌گوید چه عملیاتی وجود دارد؛ اجرای آن‌ها در ProductService است.
public interface IProductService
{
    // سناریوی ثبت محصول و برگرداندن نتیجه ثبت‌شده.
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken);

    // سناریوی دریافت یک محصول؛ اگر پیدا نشود null برمی‌گرداند.
    Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    // سناریوی دریافت همه محصولات.
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken);

    // سناریوی ویرایش محصول؛ اگر شناسه وجود نداشته باشد null برمی‌گرداند.
    Task<ProductResponse?> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken);

    // سناریوی حذف محصول؛ مقدار true یعنی حذف انجام شده است.
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);

    // سناریوی افزایش موجودی؛ اگر محصول پیدا نشود null برمی‌گرداند.
    Task<ProductResponse?> IncreaseStockAsync(Guid id, int quantity, CancellationToken cancellationToken);

    // سناریوی کاهش موجودی؛ اگر محصول پیدا نشود null برمی‌گرداند.
    Task<ProductResponse?> DecreaseStockAsync(Guid id, int quantity, CancellationToken cancellationToken);
}
