using Microsoft.EntityFrameworkCore; // برای تنظیم اتصال EF Core به SQL Server.
using Microsoft.Extensions.Configuration; // برای خواندن تنظیمات برنامه.
using Microsoft.Extensions.DependencyInjection; // برای ثبت سرویس‌ها در مخزن تزریق وابستگی.
using ShopArchitecture.Application.Products; // برای دسترسی به قرارداد مخزن.
using ShopArchitecture.Infrastructure.Persistence; // برای دسترسی به پیاده‌سازی دیتابیس.

namespace ShopArchitecture.Infrastructure;

// این کلاس سرویس‌های مربوط به زیرساخت را یکجا در برنامه ثبت می‌کند.
public static class DependencyInjection
{
    // این متد تنظیمات و سرویس‌های Infrastructure را به برنامه اضافه می‌کند.
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, // محل ثبت سرویس‌ها.
        IConfiguration configuration) // تنظیمات خوانده‌شده از فایل‌ها و محیط اجرا.
    {
        // رشته اتصال دیتابیس را با نام ShopDatabase می‌خوانیم.
        var connectionString = configuration.GetConnectionString("ShopDatabase")
            // اگر رشته اتصال وجود نداشت، برنامه با پیام روشن متوقف می‌شود.
            ?? throw new InvalidOperationException("Connection string 'ShopDatabase' was not found.");

        // به EF Core می‌گوییم از ارائه‌دهنده SQL Server و این رشته اتصال استفاده کند.
        services.AddDbContext<ShopDbContext>(options =>
            options.UseSqlServer(connectionString));

        // هر بار که در یک درخواست به قرارداد مخزن نیاز شد، ProductRepository ساخته می‌شود.
        services.AddScoped<IProductRepository, ProductRepository>();

        // مجموعه سرویس‌های ثبت‌شده را برای زنجیره‌کردن تنظیمات برمی‌گردانیم.
        return services;
    }
}
