using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopArchitecture.Application.Messaging;
using ShopArchitecture.Application.Products;
using ShopArchitecture.Infrastructure.Caching;
using ShopArchitecture.Infrastructure.Messaging;
using ShopArchitecture.Infrastructure.Persistence;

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
            options.Configuration = configuration["Redis:Configuration"] ?? "localhost:6379";
            options.InstanceName = configuration["Redis:InstanceName"] ?? "ShopArchitecture:";
        });

        // قرارداد کش به پیاده‌سازی Redis متصل می‌شود.
        services.AddScoped<IProductCache, RedisProductCache>();

        // تنظیمات RabbitMQ از فایل تنظیمات خوانده می‌شوند.
        var rabbitMqOptions = new RabbitMqOptions
        {
            HostName = configuration["RabbitMq:HostName"] ?? "localhost",
            Port = int.TryParse(configuration["RabbitMq:Port"], out var port) ? port : 5672,
            UserName = configuration["RabbitMq:UserName"] ?? "guest",
            Password = configuration["RabbitMq:Password"] ?? "guest",
            VirtualHost = configuration["RabbitMq:VirtualHost"] ?? "/",
            ExchangeName = configuration["RabbitMq:ExchangeName"] ?? "shop.events",
            ProductStockDecreasedQueue = configuration["RabbitMq:ProductStockDecreasedQueue"]
                ?? "shop.product-stock-decreased",
            Enabled = bool.TryParse(configuration["RabbitMq:Enabled"], out var enabled) && enabled
        };

        // تنظیمات به صورت مشترک در اختیار فرستنده و مصرف‌کننده قرار می‌گیرد.
        services.AddSingleton(rabbitMqOptions);

        if (rabbitMqOptions.Enabled)
        {
            // در حالت فعال، پیاده‌سازی واقعی فرستنده ثبت می‌شود.
            services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();

            // مصرف‌کننده به صورت سرویس پس‌زمینه با شروع برنامه اجرا می‌شود.
            services.AddHostedService<ProductStockDecreasedConsumer>();
        }
        else
        {
            // در حالت غیرفعال، برنامه بدون نیاز به اجرای RabbitMQ نیز بالا می‌آید.
            services.AddSingleton<IEventPublisher, DisabledEventPublisher>();
        }

        return services;
    }
}
