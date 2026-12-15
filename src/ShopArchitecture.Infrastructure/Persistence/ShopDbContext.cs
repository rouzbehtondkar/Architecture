using Microsoft.EntityFrameworkCore; // ابزارهای اصلی کار با EF Core.
using ShopArchitecture.Domain.Entities; // موجودیت‌هایی که قرار است در دیتابیس ذخیره شوند.

namespace ShopArchitecture.Infrastructure.Persistence;

// این کلاس پل اصلی بین کد برنامه و دیتابیس در EF Core است.
public sealed class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
    // این ویژگی مجموعه محصولات را در مدل دیتابیس معرفی می‌کند.
    public DbSet<Product> Products => Set<Product>();

    // این متد شکل ذخیره‌سازی موجودیت‌ها را برای EF Core مشخص می‌کند.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // تنظیمات مربوط به جدول محصولات را تعریف می‌کنیم.
        modelBuilder.Entity<Product>(entity =>
        {
            // نام جدول در SQL Server برابر Products خواهد بود.
            entity.ToTable("Products");

            // شناسه محصول، کلید اصلی جدول است.
            entity.HasKey(product => product.Id);

            // نام اجباری است و حداکثر ۱۵۰ کاراکتر دارد.
            entity.Property(product => product.Name).HasMaxLength(150).IsRequired();

            // توضیحات اختیاری است و حداکثر ۱۰۰۰ کاراکتر دارد.
            entity.Property(product => product.Description).HasMaxLength(1000);

            // قیمت اجباری است و با دقت ۱۸ رقم و ۲ رقم اعشار ذخیره می‌شود.
            entity.Property(product => product.Price).HasPrecision(18, 2).IsRequired();

            // موجودی باید مقدار داشته باشد.
            entity.Property(product => product.Stock).IsRequired();

            // زمان ایجاد محصول باید مقدار داشته باشد.
            entity.Property(product => product.CreatedAtUtc).IsRequired();
        });
    }
}
