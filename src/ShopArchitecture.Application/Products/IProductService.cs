namespace ShopArchitecture.Application.Products;

// این قرارداد فقط عملیات مربوط به مشخصات و چرخه عمر محصول را تعریف می‌کند.
// کنترلر وب به این قرارداد وابسته است، نه به کلاس اجرایی ProductService.
public interface IProductService
{
    // سناریوی ثبت محصول و برگرداندن نتیجه ثبت‌شده.
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken);

    // سناریوی دریافت یک محصول؛ اگر پیدا نشود null برمی‌گرداند.
    Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    // سناریوی دریافت همه محصولات.
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken);

    // سناریوی ویرایش مشخصات محصول؛ اگر شناسه وجود نداشته باشد null برمی‌گرداند.
    Task<ProductResponse?> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken);

    // سناریوی حذف محصول؛ مقدار true یعنی حذف انجام شده است.
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
