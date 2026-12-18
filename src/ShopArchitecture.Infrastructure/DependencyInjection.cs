using Microsoft.EntityFrameworkCore; // برای پیکربندی اتصال پایگاه داده با کمک چارچوب داده.
using Microsoft.Extensions.Configuration; // برای خواندن مقادیر فایل‌های تنظیمات.
using Microsoft.Extensions.DependencyInjection; // برای ثبت و ساخت خودکار وابستگی‌های برنامه.
using ShopArchitecture.Application.Products; // برای دسترسی به قراردادهای مخزن و کش.
using ShopArchitecture.Infrastructure.Caching; // برای دسترسی به پیاده‌سازی کش با Redis.
using ShopArchitecture.Infrastructure.Persistence; // برای دسترسی به پیاده‌سازی ارتباط با دیتابیس.

namespace ShopArchitecture.Infrastructure;

// نقطه مرکزی ثبت سرویس‌های لایه زیرساخت در برنامه.
public static class DependencyInjection
{
    // این متد با فراخوانی در زمان راه‌اندازی برنامه، وابستگی‌های زیرساخت را ثبت می‌کند.
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // رشته اتصال دیتابیس از تنظیمات خوانده می‌شود.
        // اگر وجود نداشته باشد، برنامه با خطای روشن متوقف می‌شود تا تنظیم ناقص پنهان نماند.
        var connectionString = configuration.GetConnectionString("ShopDatabase")
            ?? throw new InvalidOperationException("Connection string 'ShopDatabase' was not found.");

        // تنظیم و ثبت زمینه کار با دیتابیس؛ طول عمر آن برای هر درخواست جداگانه است.
        services.AddDbContext<ShopDbContext>(options =>
            options.UseSqlServer(connectionString));

        // هر زمان لایه برنامه IProductRepository بخواهد، پیاده‌سازی دیتابیسی آن ساخته می‌شود.
        services.AddScoped<IProductRepository, ProductRepository>();

        // سرویس حافظه موقت توزیع‌شده را با ارائه‌دهنده Redis ثبت می‌کنیم.
        services.AddStackExchangeRedisCache(options =>
        {
            // نشانی Redis از تنظیمات خوانده می‌شود؛ در نبود مقدار، نشانی محلی استفاده می‌شود.
            options.Configuration = configuration["Redis:Configuration"] ?? "localhost:6379";

            // این پیشوند به کلیدهای ذخیره‌شده اضافه می‌شود تا کلیدهای این برنامه از برنامه‌های دیگر جدا باشند.
            options.InstanceName = configuration["Redis:InstanceName"] ?? "ShopArchitecture:";
        });

        // قرارداد کش به پیاده‌سازی Redis متصل می‌شود.
        // سرویس‌های لایه برنامه فقط IProductCache را درخواست می‌کنند و از نوع واقعی پیاده‌سازی خبر ندارند.
        services.AddScoped<IProductCache, RedisProductCache>();

        return services;
    }
}
