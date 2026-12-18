using ShopArchitecture.Domain.Entities; // برای استفاده از موجودیت Product در قرارداد مخزن.

namespace ShopArchitecture.Application.Products;

// این قرارداد می‌گوید برنامه برای کار با محصولات به چه عملیات ذخیره‌سازی نیاز دارد.
// خود این لایه نمی‌داند اطلاعات دقیقاً در SQL Server ذخیره می‌شوند یا جای دیگر.
// پیاده‌سازی واقعی این قرارداد در لایه Infrastructure قرار دارد.
public interface IProductRepository
{
    // محصول جدید را برای ذخیره شدن آماده می‌کند.
    Task AddAsync(Product product, CancellationToken cancellationToken);

    // محصول را با شناسه پیدا می‌کند؛ اگر وجود نداشت null برمی‌گرداند.
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    // فهرست محصولات را برمی‌گرداند.
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken);

    // محصولی را برای حذف علامت‌گذاری می‌کند.
    void Remove(Product product);

    // تغییرات آماده‌شده را در منبع داده ثبت می‌کند.
    // جدا بودن این متد باعث می‌شود چند تغییر در یک مرحله ذخیره شوند.
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
