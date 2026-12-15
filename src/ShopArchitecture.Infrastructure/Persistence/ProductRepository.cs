using Microsoft.EntityFrameworkCore; // برای اجرای پرس‌وجوها و عملیات EF Core.
using ShopArchitecture.Application.Products; // برای پیاده‌سازی قرارداد IProductRepository.
using ShopArchitecture.Domain.Entities; // برای کار با موجودیت Product.

namespace ShopArchitecture.Infrastructure.Persistence;

// این کلاس قرارداد مخزن را با استفاده از EF Core و دیتابیس پیاده‌سازی می‌کند.
public sealed class ProductRepository(ShopDbContext dbContext) : IProductRepository
{
    // محصول را به مجموعه تحت مدیریت EF Core اضافه می‌کند.
    public async Task AddAsync(Product product, CancellationToken cancellationToken) =>
        await dbContext.Products.AddAsync(product, cancellationToken);

    // محصولی را پیدا می‌کند که شناسه آن با شناسه ورودی برابر باشد.
    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Products.FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

    // همه محصولات را بدون فعال کردن رهگیری تغییرات دریافت می‌کند؛ برای خواندن صرفه‌جویی بیشتری دارد.
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Products
            .AsNoTracking() // به EF Core می‌گوییم تغییرات این داده‌ها را دنبال نکند.
            .OrderBy(product => product.Name) // نتیجه را بر اساس نام مرتب می‌کنیم.
            .ToListAsync(cancellationToken); // پرس‌وجو را اجرا و نتیجه را به فهرست تبدیل می‌کنیم.

    // محصول را به عنوان موردی که باید حذف شود به EF Core معرفی می‌کند.
    public void Remove(Product product) => dbContext.Products.Remove(product);

    // تمام تغییرات ثبت‌نشده این واحد کاری را در دیتابیس ذخیره می‌کند.
    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
