using Microsoft.EntityFrameworkCore; // برای تنظیم اتصال EF Core به SQL Server.
using Microsoft.Extensions.Configuration; // برای خواندن تنظیمات برنامه.
using Microsoft.Extensions.DependencyInjection; // برای ثبت سرویس‌ها در مخزن تزریق وابستگی.
using ShopArchitecture.Application.Products; // برای دسترسی به قراردادهای محصولات و کش.
using ShopArchitecture.Infrastructure.Caching; // برای پیاده‌سازی Redis.
using ShopArchitecture.Infrastructure.Persistence; // برای دسترسی به پیاده‌سازی دیتابیس.

namespace ShopArchitecture.Infrastructure;

// این کلاس سرویس‌های مربوط به زیرساخت را یکجا در برنامه ثبت می‌کند.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ShopDatabase")
            ?? throw new InvalidOperationException("Connection string 'ShopDatabase' was not found.");

        services.AddDbContext<ShopDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IProductRepository, ProductRepository>();

        // اتصال Redis و کش توزیع‌شده را ثبت می‌کنیم.
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration["Redis:Configuration"] ?? "localhost:6379";
            options.InstanceName = configuration["Redis:InstanceName"] ?? "ShopArchitecture:";
        });

        // هر درخواست از همین پیاده‌سازی برای خواندن و نوشتن کش محصولات استفاده می‌کند.
        services.AddScoped<IProductCache, RedisProductCache>();

        return services;
    }
}
